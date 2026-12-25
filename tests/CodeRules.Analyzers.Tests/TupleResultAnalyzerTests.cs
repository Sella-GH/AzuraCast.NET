using System.Threading.Tasks;

using Xunit;

namespace CodeRules.Analyzers.Tests;

public sealed class TupleResultAnalyzerTests
{
    [Fact]
    public async Task ReportsPublicAndInternalMethodsThatReturnTuplesAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            public class C
            {
                public (int Id, string Name) {|RUL0005:Get|}() => default;

                internal (int, int) {|RUL0005:Pair|}() => default;

                protected internal static (int, int, int) {|RUL0005:Triple|}() => default;

                public System.ValueTuple<int, int> {|RUL0005:Explicit|}() => default;
            }
            """);

    [Fact]
    public async Task ReportsNullableAndAsynchronousTupleResultsAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            using System.Threading.Tasks;

            public class C
            {
                public (int, int)? {|RUL0005:Maybe|}() => null;

                public Task<(int, int)> {|RUL0005:GetAsync|}() => Task.FromResult((1, 2));

                public ValueTask<(int, string)> {|RUL0005:GetValueAsync|}() => default;
            }
            """);

    [Fact]
    public async Task ReportsInGenericNestedAndPartialTypesAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            public partial class Outer<T>
            {
                public class Inner
                {
                    public (T, int) {|RUL0005:Get|}() => default;
                }

                public (T, T) {|RUL0005:Pair|}<TOther>(TOther other) => default;
            }

            public partial class Outer<T>
            {
                internal (int, int) {|RUL0005:More|}() => default;
            }
            """);

    [Fact]
    public async Task DoesNotReportOtherReturnTypesAndMembersAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            using System.Threading.Tasks;

            public class C
            {
                public int Count() => 0;

                public Task<int> CountAsync() => Task.FromResult(0);

                public (int, int) Property { get; }

                private (int, int) Hidden() => default;

                private protected (int, int) {|RUL0005:Shared|}() => default;

                protected (int, int) {|RUL0005:Derived|}() => default;

                private class Inner
                {
                    public (int, int) {|RUL0005:Get|}() => default;
                }

                public int Local()
                {
                    (int, int) Pair() => default;

                    return Pair().Item1;
                }
            }
            """);

    [Fact]
    public async Task DoesNotReportMethodsOfTestProjectsAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>
        (
            """
            public class C
            {
                public (int, int) Get() => default;
            }
            """,
            isTestProject: true
        );

    [Fact]
    public async Task DoesNotReportMethodsThatAnOverrideOrAnInterfaceDictatesAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            public interface IPair
            {
                (int, int) {|RUL0005:Get|}();

                (int, int) {|RUL0005:Other|}();
            }

            public abstract class Base
            {
                public abstract (int, int) {|RUL0005:Make|}();
            }

            public class Derived : Base, IPair
            {
                public override (int, int) Make() => default;

                public (int, int) Get() => default;

                (int, int) IPair.Other() => default;
            }
            """);
}
