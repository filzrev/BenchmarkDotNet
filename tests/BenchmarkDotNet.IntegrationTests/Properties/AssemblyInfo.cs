using BenchmarkDotNet.IntegrationTests.Xunit;
using Xunit.Sdk;

[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly, DisableTestParallelization = true)]
[assembly: TestCollectionOrderer(CustomTestCollectionOrderer.TypeName, CustomTestCollectionOrderer.AssembyName)]
[assembly: CustomBeforeAfterTest]
