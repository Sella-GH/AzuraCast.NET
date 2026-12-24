#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckWorkflowTrigger'

    function script:New-Workflow([string]$Name, [string[]]$Line)
    {
        $path = Join-Path $TestDrive $Name
        Set-Content -LiteralPath $path -Value $Line

        return $path
    }
}

Describe 'Get-WorkflowTrigger' {
    It 'reads <Form>' -ForEach @(
        @{ Form = 'a block'; Line = @('name: A', 'on:', '  workflow_dispatch:', '  push:', 'jobs:', '  x:', '    runs-on: y'); Expected = @('workflow_dispatch', 'push') }
        @{ Form = 'an inline list'; Line = @('on: [push, workflow_call]'); Expected = @('push', 'workflow_call') }
        @{ Form = 'a single event'; Line = @('on: push'); Expected = @('push') }
        @{ Form = 'a block of four spaces with settings'; Line = @('on:', '    push:', '        branches: [main]', '    workflow_dispatch:', 'jobs:'); Expected = @('push', 'workflow_dispatch') }
        @{ Form = 'a list'; Line = @('on:', '  - push', '  - workflow_dispatch', 'jobs:'); Expected = @('push', 'workflow_dispatch') }
        @{ Form = 'an inline list of quoted events with a comment'; Line = @("on: ['push', `"workflow_call`"] # both"); Expected = @('push', 'workflow_call') }
        @{ Form = 'a double-quoted key'; Line = @('"on":', '  push:'); Expected = @('push') }
        @{ Form = 'a single-quoted key'; Line = @("'on':", '  push:'); Expected = @('push') }
        @{ Form = 'comments and blank lines in the block'; Line = @('on:', '# a comment at the margin', '', '    # an indented comment', '    push:', '', '# another', '    workflow_dispatch:'); Expected = @('push', 'workflow_dispatch') }
    ) {
        Get-WorkflowTrigger -Path (New-Workflow 'a.yml' $Line) | Should -Be $Expected
    }

    It 'fails on <Form>, in which an event could hide' -ForEach @(
        @{ Form = 'a list in brackets that goes on in the next line'; Line = @('on: [workflow_dispatch,', '  push]', 'jobs:') }
        @{ Form = 'a list in brackets that starts in the next line'; Line = @('on:', '  [push,', '  workflow_dispatch', '  ]', 'jobs:') }
        @{ Form = 'a mapping in braces'; Line = @('on: { workflow_dispatch: , push: }') }
        @{ Form = 'an anchor'; Line = @('on: &events [push]') }
        @{ Form = 'an empty list'; Line = @('on: []') }
    ) {
        { Get-WorkflowTrigger -Path (New-Workflow 'hidden.yml' $Line) } | Should -Throw -ExpectedMessage '*hidden.yml could not be read*'
    }

    It 'fails with the file name when the key on holds no event' {
        { Get-WorkflowTrigger -Path (New-Workflow 'empty.yml' @('on:', '# nothing here', 'jobs:')) } | Should -Throw -ExpectedMessage '*empty.yml*'
    }
}

Describe 'Get-WorkflowTriggerProblem' {
    It 'lets a workflow start by hand and through another workflow' {
        $file = Get-Item (New-Workflow 'hand.yml' @('on:', '  workflow_dispatch:', '  workflow_call:'))
        Get-WorkflowTriggerProblem -File $file -Allowed @{} | Should -BeNullOrEmpty
    }

    It 'names a workflow that starts on <_>' -ForEach 'push', 'pull_request', 'pull_request_target', 'schedule' {
        $file = Get-Item (New-Workflow 'own.yaml' @('on:', '  workflow_dispatch:', "  ${_}:"))
        Get-WorkflowTriggerProblem -File $file -Allowed @{} | Should -Be "own.yaml: $_ is not allowed"
    }

    It 'lets only the named workflow start on its event' {
        $named = Get-Item (New-Workflow 'ci.yml' @('on: [push, schedule]'))
        $other = Get-Item (New-Workflow 'other.yml' @('on: push'))
        Get-WorkflowTriggerProblem -File $named -Allowed @{ 'ci.yml' = 'push', 'schedule' } | Should -BeNullOrEmpty
        Get-WorkflowTriggerProblem -File $named, $other -Allowed @{ 'ci.yml' = 'push' } | Should -Be @('ci.yml: schedule is not allowed', 'other.yml: push is not allowed')
    }

    It 'names a workflow whose events it cannot read' {
        $broken = Get-Item (New-Workflow 'broken.yml' @('on:', 'jobs:'))
        $hidden = Get-Item (New-Workflow 'hidden.yml' @('on: [workflow_dispatch,', '  push]', 'jobs:'))
        Get-WorkflowTriggerProblem -File $broken, $hidden -Allowed @{} | Should -Be @('broken.yml: no event could be read from on:', 'hidden.yml: no event could be read from on:')
    }
}
