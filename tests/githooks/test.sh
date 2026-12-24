#!/usr/bin/env bash
# Tests the hooks of .githooks/ in throwaway repositories, through real git commit calls:
# pre-commit refuses a staged comment that records a plan step, a semicolon in an exception message, a dash in a text file and a Markdown file with a finding of the documentation check,
# passes a clean file and a merge in progress, runs the project part and runs from a worktree.
set -uo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
# Without set -e a failed mktemp or cd would run every git command below in the checkout that started the test
work="$(mktemp -d)" || exit 1
trap 'rm -rf "${work}"' EXIT
failures=0

check() { # <description> <expected exit code> <actual exit code>
    if [ "$2" = "$3" ]; then
        echo "ok: $1"
    else
        echo "FAIL: $1 (exit code $3, expected $2)"
        failures=$((failures + 1))
    fi
}

# Runs a command with its output in ${work}/out, and sets status to its exit code
run() {
    status=0
    "$@" > "${work}/out" 2>&1 || status=$?
}

# The hook must be executable in the index, or git skips it
mode="$(git -C "${root}" ls-files -s .githooks/pre-commit | cut -d' ' -f1)"
check 'the executable bit of pre-commit is set in the index' 100755 "${mode}"

# The hooks run from a copy of pre-commit and the scripts, because the project part needs files that the throwaway repository lacks
hooks="${work}/copy/.githooks"
mkdir -p "${hooks}"
cp "${root}/.githooks/pre-commit" "${hooks}/pre-commit"
cp -R "${root}/scripts" "${work}/copy/scripts"
chmod +x "${hooks}/pre-commit"

repository="${work}/repo"
git init --quiet --initial-branch=main "${repository}" || exit 1
cd "${repository}" || exit 1
git config user.name test
git config user.email test@example.test
git config commit.gpgsign false
git config tag.gpgsign false
git config core.autocrlf false
git config core.hooksPath "${hooks}"
printf 'one\n' > one.txt
git add --all
git commit --quiet --no-verify --message one

printf '// Kept for later, as the plan says: %s.\n' 'per step 3' > plan.cs
git add plan.cs
run git commit --message plan
check 'pre-commit refuses a staged plan-rationale comment' 1 "${status}"
grep -q 'plan-rationale' "${work}/out" || { echo "FAIL: the output does not name the plan-rationale rule"; failures=$((failures + 1)); }

printf 'throw new System.InvalidOperationException("First; second.");\n' > text.cs
git add text.cs
git rm --quiet --cached plan.cs
rm plan.cs
run git commit --message text
check 'pre-commit refuses a semicolon in an exception message' 1 "${status}"
grep -q 'user-text-semicolon' "${work}/out" || { echo "FAIL: the output does not name the user-text-semicolon rule"; failures=$((failures + 1)); }

printf '// A clean comment.\n' > text.cs
git add text.cs
run git commit --message clean
check 'pre-commit passes a clean staged file' 0 "${status}"

printf '1\342\200\2233\n' > range.txt
git add range.txt
run git commit --message range
check 'pre-commit refuses a staged en dash in a text file' 1 "${status}"
grep -q ': dash:' "${work}/out" || { echo "FAIL: the output does not name the dash rule"; failures=$((failures + 1)); }
git rm --quiet --cached range.txt
rm range.txt

printf '# Read me\n\nOne \342\200\224 two.\n' > README.md
git add README.md
run git commit --message readme
check 'pre-commit refuses a staged Markdown file with an em dash' 1 "${status}"
grep -q '\[dash\]' "${work}/out" || { echo "FAIL: the output does not name the dash rule"; failures=$((failures + 1)); }

printf '# Read me\n\nOne, two.\n' > README.md
git add README.md
run git commit --message readme
check 'pre-commit passes a clean staged Markdown file' 0 "${status}"

printf 'echo "from the project"\nexit 3\n' > "${hooks}/pre-commit-project"
printf 'two\n' > two.txt
git add two.txt
run git commit --message two
check 'pre-commit refuses when the project part fails' 1 "${status}"
grep -q 'from the project' "${work}/out" || { echo "FAIL: the project part did not run"; failures=$((failures + 1)); }
printf 'exit 0\n' > "${hooks}/pre-commit-project"
run git commit --message two
check 'pre-commit passes when the project part passes' 0 "${status}"
rm "${hooks}/pre-commit-project"

git switch --quiet --create other
printf 'other\n' > other.txt
git add other.txt
git commit --quiet --message other
git switch --quiet main
git merge --quiet --no-commit --no-ff other
printf '// Done %s.\n' 'per the plan' > merged.cs
git add merged.cs
run git commit --message merge
check 'pre-commit skips a merge in progress' 0 "${status}"

mkdir -p side-trees
git worktree add --quiet side-trees/side -b side
(
    cd side-trees/side || exit 1
    printf '// Done %s.\n' 'per the plan' > side.cs
    git add side.cs
    git commit --message side
) > "${work}/out" 2>&1
status=$?
check 'pre-commit runs in a worktree' 1 "${status}"
grep -q 'plan-rationale' "${work}/out" || { echo "FAIL: the worktree output does not name the plan-rationale rule"; failures=$((failures + 1)); }

if [ "${failures}" -gt 0 ]; then
    echo "${failures} failure(s)."
    exit 1
fi
echo "ok: githooks"
