using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Analyzers.Tests;

public sealed class ObjectInitializerArgumentAnalyzerTests
{
    private static async Task RunAsync(string statement, bool isTestProject = false)
    {
        string source = $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq.Expressions;

            internal sealed class Item
            {
                public Item() { }

                public Item(int id) => Id = id;

                public int Id { get; set; }

                public Item? Child { get; set; }

                public List<int> Numbers { get; } = [];

                public List<Item>? Children { get; set; }
            }

            internal sealed class Holder
            {
                public Holder(Item item) { }

                public Holder(params Item[] items) { }

                public Item this[Item key] => key;
            }

            internal class Sample
            {
                private static void Take(Item item) { }

                private static Item Create(Item item) => item;

                private static void TakeMany(params Item[] items) { }

                private static void TakeObject(object value) { }

                private static void TakeOptional(int count = 0, Item? item = null) { }

                private static void TakeGeneric<T>(T value) { }

                private void Run(List<Item> items, Dictionary<string, Item> map, Action<Item> action, Func<Item, int> function, HashSet<Item> set, Item existing)
                {
            {{statement}}
                }
            }
            """;

        await AnalyzerRunner.VerifyAsync<ObjectInitializerArgumentAnalyzer>(source, isTestProject);
    }

    private static async Task RunDeclarationAsync(string declaration)
        => await AnalyzerRunner.VerifyAsync<ObjectInitializerArgumentAnalyzer>($$"""
            internal sealed class Opt { public int X { get; set; } }

            internal class B
            {
                public B() { }

                public B(Opt opt) { }
            }

            {{declaration}}
            """);

    [Fact]
    public async Task ReportsTheCreationOfATypeParameterAsync()
        => await RunDeclarationAsync("""
            internal interface IOpt { int X { get; set; } }

            internal static class Creator
            {
                private static void Take(IOpt opt) { }

                private static void Run<T>()
                    where T : class, IOpt, new()
                {
                    Take({|AZN0004:new T { X = 1 }|});
                }
            }
            """);

    [Theory]
    [InlineData("Take({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("Take({|AZN0004:new Item() { Id = 1 }|});")]
    [InlineData("Take({|AZN0004:new Item(1) { Child = null }|});")]
    [InlineData("Take({|AZN0004:new() { Id = 1 }|});")]
    [InlineData("Take(item: {|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("TakeOptional(item: {|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("TakeObject({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("TakeGeneric({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("TakeMany({|AZN0004:new Item { Id = 1 }|}, {|AZN0004:new Item { Id = 2 }|});")]
    [InlineData("TakeMany([{|AZN0004:new Item { Id = 1 }|}]);")]
    [InlineData("Take(({|AZN0004:new Item { Id = 1 }|}));")]
    [InlineData("items.Add({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("items.Insert(0, {|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("set.Add({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("map.Add(\"a\", {|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("action({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("action.Invoke({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("_ = function({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("Holder holder = new({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("Holder holder = new Holder({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("Holder holder = new({|AZN0004:new Item { Id = 1 }|}, {|AZN0004:new Item { Id = 2 }|});")]
    [InlineData("Holder holder = new(existing); _ = holder[{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("dynamic receiver = items; receiver.Add({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("dynamic value = existing; TakeMany(value, {|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("dynamic value = existing; Holder holder = new(value, {|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("dynamic receiver = map; _ = receiver[{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("dynamic id = 1; items.Add({|AZN0004:new Item(id) { Child = null }|});")]
    public async Task ReportsAnObjectInitialiserAsAnArgumentAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("List<Item> list = new() { {|AZN0004:new Item { Id = 1 }|} };")]
    [InlineData("List<Item> list = new List<Item> { {|AZN0004:new Item { Id = 1 }|}, {|AZN0004:new() { Id = 2 }|} };")]
    [InlineData("Dictionary<string, Item> dictionary = new() { { \"a\", {|AZN0004:new Item { Id = 1 }|} } };")]
    [InlineData("HashSet<Item> hashSet = new() { {|AZN0004:new Item { Id = 1 }|} };")]
    public async Task ReportsAnObjectInitialiserInACollectionInitialiserAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("List<Item> list = [{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("List<Item> list = [{|AZN0004:new Item { Id = 1 }|}, {|AZN0004:new() { Id = 2 }|}, existing];")]
    [InlineData("Item[] array = [{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("IReadOnlyList<Item> list = [{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("HashSet<Item> hashSet = [{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("ReadOnlySpan<Item> span = [{|AZN0004:new Item { Id = 1 }|}];")]
    [InlineData("List<Item> list = [.. items, {|AZN0004:new Item { Id = 1 }|}];")]
    public async Task ReportsAnObjectInitialiserInACollectionExpressionAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("Item item = new() { Child = new Item() { Children = [{|AZN0004:new Item() { Id = 1 }|}] } };")]
    [InlineData("Item item = new() { Children = [{|AZN0004:new Item() { Id = 1, Children = [existing] }|}] };")]
    [InlineData("Item item = new() { Children = [{|AZN0004:new() { Id = 1 }|}, existing] };")]
    [InlineData("Item item = new() { Child = new() { Children = new() { {|AZN0004:new Item() { Id = 1 }|} } } };")]
    public async Task ReportsAnObjectInitialiserElementInAMemberOfAnObjectInitialiserAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("Item item = new() { Id = 1 };")]
    [InlineData("Item item = new Item { Id = 1, Child = new Item { Id = 2 } };")]
    [InlineData("Item item = new Item { Child = new() { Id = 2 } };")]
    [InlineData("Item item; item = new Item { Id = 1 };")]
    [InlineData("Take(new Item());")]
    [InlineData("Take(new());")]
    [InlineData("Take(new Item { });")]
    [InlineData("Take(existing);")]
    [InlineData("_ = ((dynamic)new Item { Id = 1 }).ToString();")]
    [InlineData("dynamic id = 1; Item item = new Item(id) { Child = null };")]
    [InlineData("TakeGeneric(new List<int> { 1 });")]
    [InlineData("Dictionary<string, int> dictionary = new() { { \"a\", 1 } };")]
    [InlineData("Dictionary<string, Item> dictionary = new() { [\"a\"] = new Item { Id = 1 } };")]
    [InlineData("Item item = new() { Numbers = { 1, 2 } };")]
    [InlineData("List<Item> list = [new Item(), new(1)];")]
    [InlineData("List<Item> list = new() { new Item(), existing };")]
    [InlineData("Func<Item> factory = () => new Item { Id = 1 };")]
    [InlineData("Func<Item> factory = () => { return new Item { Id = 1 }; };")]
    [InlineData("Take(true ? new Item { Id = 1 } : existing);")]
    [InlineData("Take(new Item { Id = 1 } ?? existing);")]
    [InlineData("Item item = true ? new Item { Id = 1 } : existing;")]
    [InlineData("Item[] array = new[] { new Item { Id = 1 } };")]
    [InlineData("Item[] array = new Item[] { new Item { Id = 1 } };")]
    [InlineData("object boxed = new Item { Id = 1 };")]
    [InlineData("var anonymous = new { Id = 1 };")]
    [InlineData("Item item = new Item { Id = 1 }.Child!;")]
    public async Task DoesNotReportOtherShapesAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("Expression<Func<Item>> expression = () => Create(new Item { Id = 1 });")]
    [InlineData("Expression<Func<Item>> expression = () => new Holder(new Item { Id = 1 })[existing];")]
    [InlineData("Expression<Func<List<Item>>> expression = () => new List<Item> { new Item { Id = 1 } };")]
    [InlineData("Expression<Func<Item, Func<Item>>> expression = x => () => Create(new Item { Id = 1 });")]
    public async Task DoesNotReportInsideAnExpressionTreeAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("Func<Item> factory = () => Create({|AZN0004:new Item { Id = 1 }|});")]
    [InlineData("Action action2 = () => items.Add({|AZN0004:new Item { Id = 1 }|});")]
    public async Task ReportsInsideADelegateAsync(string statement)
        => await RunAsync(statement);

    [Theory]
    [InlineData("class E : B { public E() : base(new Opt { X = 1 }) { } }")]
    [InlineData("class E : B { public E() : this(1) { } public E(int x) : this(new Opt { X = x }) { } E(Opt opt) : base(opt) { } }")]
    [InlineData("class E() : B(new Opt { X = 2 });")]
    [InlineData("class E { private readonly B _b = M(new Opt { X = 1 }); static B M(Opt opt) => new(opt); }")]
    [InlineData("class E { public B P { get; } = M(new Opt { X = 1 }); static B M(Opt opt) => new(opt); }")]
    [InlineData("class E { private static readonly B[] Bs = [new(new Opt { X = 1 })]; }")]
    public async Task DoesNotReportWhereNoLocalCanBeDeclaredAsync(string declaration)
        => await RunDeclarationAsync(declaration);

    [Theory]
    [InlineData("class E { B Create() => new({|AZN0004:new Opt { X = 1 }|}); }")]
    [InlineData("class E { B P => new({|AZN0004:new Opt { X = 1 }|}); }")]
    [InlineData("class E { System.Func<B> F = () => new({|AZN0004:new Opt { X = 1 }|}); }")]
    [InlineData("class E { B Create() { return new({|AZN0004:new Opt { X = 1 }|}); } }")]
    public async Task ReportsWhereALocalCanBeDeclaredAsync(string declaration)
        => await RunDeclarationAsync(declaration);

    [Fact]
    public async Task ReportsInATestProjectAsync()
        => await RunAsync("Take({|AZN0004:new Item { Id = 1 }|});", isTestProject: true);
}
