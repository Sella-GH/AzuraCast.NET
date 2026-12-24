using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Analyzers.Tests;

public sealed class TupleResultAnalyzerTests
{
    [Fact]
    public async Task ReportsPublicAndInternalMethodsThatReturnTuplesAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            public class C
            {
                public (int Id, string Name) {|AZN0005:Get|}() => default;

                internal (int, int) {|AZN0005:Pair|}() => default;

                protected internal static (int, int, int) {|AZN0005:Triple|}() => default;

                public System.ValueTuple<int, int> {|AZN0005:Explicit|}() => default;
            }
            """);

    [Fact]
    public async Task ReportsNullableAndAsynchronousTupleResultsAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            using System.Threading.Tasks;

            public class C
            {
                public (int, int)? {|AZN0005:Maybe|}() => null;

                public Task<(int, int)> {|AZN0005:GetAsync|}() => Task.FromResult((1, 2));

                public ValueTask<(int, string)> {|AZN0005:GetValueAsync|}() => default;
            }
            """);

    [Fact]
    public async Task ReportsInGenericNestedAndPartialTypesAsync()
        => await AnalyzerRunner.VerifyAsync<TupleResultAnalyzer>("""
            public partial class Outer<T>
            {
                public class Inner
                {
                    public (T, int) {|AZN0005:Get|}() => default;
                }

                public (T, T) {|AZN0005:Pair|}<TOther>(TOther other) => default;
            }

            public partial class Outer<T>
            {
                internal (int, int) {|AZN0005:More|}() => default;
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

                private protected (int, int) AlsoHidden() => default;

                protected (int, int) Derived() => default;

                private class Inner
                {
                    public (int, int) Get() => default;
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
                (int, int) {|AZN0005:Get|}();

                (int, int) {|AZN0005:Other|}();
            }

            public abstract class Base
            {
                public abstract (int, int) {|AZN0005:Make|}();
            }

            public class Derived : Base, IPair
            {
                public override (int, int) Make() => default;

                public (int, int) Get() => default;

                (int, int) IPair.Other() => default;
            }
            """);
}
