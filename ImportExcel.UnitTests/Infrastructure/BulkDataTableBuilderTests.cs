using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using ImportExcel.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ImportExcel.UnitTests.Infrastructure
{
    [TestClass]
    public class BulkDataTableBuilderTests
    {
        [TestMethod]
        public void test_bulkdatatablebuilder_null_entities_throws()
        {
            var ex = Assert.ThrowsException<TargetInvocationException>(() =>
                InvokeFromEntities<SimpleEntity>(null, "TEST_TABLE"));

            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentNullException));
        }

        [TestMethod]
        public void test_bulkdatatablebuilder_blank_table_name_throws()
        {
            var ex = Assert.ThrowsException<TargetInvocationException>(() =>
                InvokeFromEntities(new[] { new SimpleEntity { Id = 1 } }, " "));

            Assert.IsInstanceOfType(ex.InnerException, typeof(ArgumentException));
        }

        [TestMethod]
        public void test_bulkdatatablebuilder_builds_columns_and_rows()
        {
            var table = InvokeFromEntities(new[]
            {
                new SimpleEntity { Id = 1, Name = "Alice" },
                new SimpleEntity { Id = 2, Name = "Bob" },
            }, "TEST_TABLE");

            Assert.AreEqual("TEST_TABLE", table.TableName);
            Assert.AreEqual(2, table.Columns.Count);
            Assert.AreEqual(typeof(int), table.Columns["Id"].DataType);
            Assert.AreEqual(typeof(string), table.Columns["Name"].DataType);
            Assert.AreEqual(2, table.Rows.Count);
            Assert.AreEqual(1, table.Rows[0]["Id"]);
            Assert.AreEqual("Alice", table.Rows[0]["Name"]);
        }

        [TestMethod]
        public void test_bulkdatatablebuilder_null_values_become_dbnull()
        {
            var table = InvokeFromEntities(new[] { new SimpleEntity { Id = 1, Name = null } }, "TEST_TABLE");

            Assert.AreEqual(DBNull.Value, table.Rows[0]["Name"]);
        }

        [TestMethod]
        public void test_bulkdatatablebuilder_nullable_and_enum_use_underlying_types()
        {
            var table = InvokeFromEntities(new[] { new EntityWithNullableAndEnum { Count = null, Kind = MyEnum.B } }, "TEST_TABLE");

            Assert.AreEqual(typeof(int), table.Columns["Count"].DataType);
            Assert.AreEqual(typeof(int), table.Columns["Kind"].DataType);
            Assert.AreEqual(DBNull.Value, table.Rows[0]["Count"]);
            Assert.AreEqual((int)MyEnum.B, table.Rows[0]["Kind"]);
        }

        [TestMethod]
        public void test_bulkdatatablebuilder_ignores_indexer_properties()
        {
            var table = InvokeFromEntities(new[] { new EntityWithIndexer { Id = 1 } }, "TEST_TABLE");

            Assert.IsNotNull(table.Columns["Id"]);
            Assert.IsNull(table.Columns["Item"]);
            Assert.AreEqual(1, table.Rows[0]["Id"]);
        }

        private static DataTable InvokeFromEntities<T>(IEnumerable<T> entities, string tableName) where T : class
        {
            var assembly = typeof(BulkOperationRunner).Assembly;
            var builderType = assembly.GetType("ImportExcel.Infrastructure.Data.SqlServer.BulkDataTableBuilder", throwOnError: true);
            var fromEntities = builderType.GetMethod("FromEntities", BindingFlags.Public | BindingFlags.Static);
            var generic = fromEntities.MakeGenericMethod(typeof(T));
            return (DataTable)generic.Invoke(null, new object[] { entities, tableName });
        }

        private sealed class SimpleEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        private enum MyEnum
        {
            A = 1,
            B = 2,
        }

        private sealed class EntityWithNullableAndEnum
        {
            public int? Count { get; set; }
            public MyEnum Kind { get; set; }
        }

        private sealed class EntityWithIndexer
        {
            public int Id { get; set; }

            public string this[int index]
            {
                get => "x";
                set { }
            }
        }
    }
}
