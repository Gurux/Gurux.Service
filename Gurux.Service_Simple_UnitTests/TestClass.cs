// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using System.Runtime.Serialization;
using System.ComponentModel;
using Gurux.Service.Orm.Common;
using Gurux.Service.Orm.Common.Enums;
using Gurux.Service.Orm.Enums;

namespace Gurux.Service_Simple_Unit_Test
{
    class TestItem
    {
        public string Name { get; set; } = default!;

        public string Address { get; set; } = default!;
    }

    public enum State
    {
        OK = 100,
        Failed = 200
    }

    [DataContract]
    class IndexTestClass : IUnique<int>
    {
        [DataMember(Name = "ID"), Index]
        public int Id { get; set; }
    }

    [DataContract]
    class UniqueIndexTestClass : IUnique<int>
    {
        [DataMember, Index(Unique = true)]
        public int Id { get; set; }
    }

    [DataContract]
    class AutoIncreamentTestClass : IUnique<int>
    {
        [DataMember(Name = "ID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember()]
        public string? Text { get; set; }
    }

    [DataContract(Name = "GuruxName")]
    class NameTestClass : IUnique<int>
    {
        [DataMember(), AutoIncrement]
        public int Id { get; set; }
    }

    [DataContract]
    class NullableTest : IUnique<int>
    {
        [DataMember()]
        public int Id { get; set; }

        [DataMember()]
        public sbyte? SignedByte { get; set; }

        [DataMember()]
        public Int16? Int16 { get; set; }

        [DataMember()]
        public Int32? Int32 { get; set; }

        [DataMember()]
        public Int64? Int64 { get; set; }

        [DataMember()]
        public byte? Byte { get; set; }

        [DataMember()]
        public UInt16? UInt16 { get; set; }

        [DataMember()]
        public UInt32? UInt32 { get; set; }

        [DataMember()]
        public UInt64? UInt64 { get; set; }

        [DataMember()]
        public Guid? Guid { get; set; }

        [DataMember()]
        public DateTime? DateTime { get; set; }

        [DataMember()]
        public TimeSpan? TimeSpan { get; set; }

        [DataMember()]
        public string Text { get; set; } = default!;

        [DataMember()]
        public float? Float { get; set; }

        [DataMember()]
        public double? Double { get; set; }

        [DataMember()]
        public char? Char { get; set; }

        [DataMember()]
        public bool? Bool { get; set; }

        [DataMember()]
        public DateTimeOffset? DateTimeOffset { get; set; }

        [DataMember()]
        public decimal? Decimal { get; set; }

        [DataMember()]
        public byte[] ByteArray { get; set; } = default!;

        [DataMember()]
        public char[] CharArray { get; set; } = default!;
    }

    [DataContract]
    class TestIDClass : IUnique<long>
    {
        [DataMember(Name = "ID"), AutoIncrement]

        public long Id { get; set; }

        [DataMember]
        public string Text { get; set; } = default!;
    }

    [DataContract]
    class CollectionTestClass : IUnique<long>
    {
        [DataMember(Name = "ID"), AutoIncrement]
        public long Id { get; set; } = default!;

        [DataMember]
        public string Text { get; set; } = default!;

        [DataMember(Name = "TestClassID"), ForeignKey]
        public TestClass[] Items { get; set; } = default!;

        [DataMember(Name = "Items2ID"), ForeignKey]
        public List<TestIDClass> Items2 { get; set; } = default!;
    }

    [DataContract]
    class CircularRelation1 : IUnique<int>
    {
        [DataMember(Name = "ID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember, ForeignKey]
        public CircularRelation2? Target { get; set; }
    }

    [DataContract]
    class CircularRelation2 : IUnique<int>
    {
        [DataMember(Name = "ID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember, ForeignKey]
        public CircularRelation1? Target { get; set; }

    }

    [DataContract]
    class TestClass : IUnique<int>
    {
        static public TestClass CreateTestClass(int index)
        {
            TestClass item = new()
            {
                Guid = Guid.NewGuid(),
                Time = DateTime.Now,
                Text2 = "Gurux" + index.ToString(),
                Text3 = "[]{]:\"\"",
                Text4 = "\"Gurux\"",
                FloatTest = 1.1F,
                DoubleTest = 2.2,
                Items = new TestItem[2]
            };
            item.Items[0] = new TestItem
            {
                Name = "Item1",
                Address = "Gurux01"
            };
            item.Items[1] = new TestItem
            {
                Name = "Item2",
                Address = "Gurux02"
            };
            item.Span = new TimeSpan(1, 2, 3);
            item.Object = 123;
            return item;
        }

        public void Verify(TestClass expected)
        {
            Assert.AreEqual(expected.Guid, Guid);
            Assert.AreEqual(expected.Time.ToString(), Time.ToString());
            Assert.AreEqual(expected.Text, Text);
            Assert.AreEqual(expected.Text2, Text2);
            Assert.AreEqual(expected.Text3, Text3);
            Assert.AreEqual(expected.Text4, Text4);
            Assert.AreEqual(expected.FloatTest, FloatTest);
            Assert.AreEqual(expected.DoubleTest, DoubleTest);
            Assert.AreEqual(expected.Span, Span);
            if (Items != null)
            {
                Assert.IsNotNull(expected.Items);
                Assert.HasCount(expected.Items.Length, Items);
                Assert.AreEqual(expected.Items[0].Address, Items[0].Address);
                Assert.AreEqual(expected.Items[0].Name, Items[0].Name);
                Assert.AreEqual(expected.Items[1].Address, Items[1].Address);
                Assert.AreEqual(expected.Items[1].Name, Items[1].Name);
            }
            else
            {
                Assert.IsNull(expected.Items);
            }
        }

        [DataMember(Name = "ID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember()]
        [DefaultValue(null)]
        public Guid Guid { get; set; }

        [DataMember()]
        [Filter(FilterType.GreaterOrEqual)]
        public DateTime Time { get; set; }

        [DataMember(Name = "Text")]
        public String Text { get; set; } = default!;

        [DataMember(Name = "SimpleText")]
        [Filter(FilterType.Exact)]
        public String Text2 { get; set; } = default!;

        [DataMember()]
        [DefaultValue(null)]
        [Filter(FilterType.Exact)]
        public String Text3 { get; set; } = default!;

        [DataMember()]
        public String Text4 { get; set; } = default!;

        [DataMember()]
        public bool BooleanTest { get; set; }

        [DataMember()]
        public int IntTest { get; set; }

        [DataMember()]
        public double DoubleTest { get; set; }

        [DataMember()]
        public float FloatTest { get; set; }

        [DataMember()]
        public TimeSpan Span { get; set; }

        [DataMember()]
        public object? Object { get; set; }

        [DataMember(), Gurux.Service.Orm.Common.Ignore]
        public TestItem[]? Items { get; set; }

        [DataMember()]
        [DefaultValue(State.OK)]
        [Filter(FilterType.Exact, State.OK)]
        public State Status { get; set; }
    }

    [DataContract]
    public class Supplier : IUnique<int>
    {
        [DataMember(Name = "SupplierID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Text { get; set; } = default!;

        [DataMember()]
        public List<Product> Items { get; set; }

        [DataMember()]
        public List<Product2> NewProducts { get; set; }

        public Supplier()
        {
            Items = [];
            NewProducts = [];
        }
    }

    [DataContract]
    public class Product : IUnique<int>
    {
        [DataMember(Name = "ProductID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Text { get; set; } = default!;

        [DataMember(Name = "TargetID"), ForeignKey(typeof(Supplier))]
        public int SupplierID { get; set; }
    }

    [DataContract]
    public class Product2 : IUnique<int>
    {
        [DataMember(Name = "Product2ID"), AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Text { get; set; } = default!;

        [DataMember(Name = "Target2ID"), ForeignKey]
        public Supplier? Supplier { get; set; }
    }

    [DataContract]
    public class TestClass2 : IUnique<int>
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember(Name = "ParentID"), ForeignKey(typeof(TestClass))]
        public int Parent { get; set; }

        [DataMember()]
        public string Name { get; set; } = default!;
    }

    [DataContract]
    public class GXEchoRequest : IGXRequest<GXEchoResponse>
    {
        [DataMember]
        public int Id { get; set; }
    }

    [DataContract]
    public class GXEchoResponse
    {
        [DataMember]
        public int Id { get; set; }
    }

    [DataContract]
    class Company : IUnique<long>
    {
        [AutoIncrement]
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember(Name = "CountryID")]
        [ForeignKey]
        public Country? Country { get; set; }
    }

    [DataContract]
    class Company2 : IUnique<long>
    {
        [AutoIncrement]
        [DataMember]
        public long Id { get; set; }
        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember(Name = "CountryID")]
        [ForeignKey]
        public Country Country { get; set; } = default!;

        [DataMember]
        public string ExtraField { get; set; } = default!;
    }


    [DataContract]
    class Country : IUnique<int>
    {
        [DataMember(Name = "ID")]
        [AutoIncrement]
        public int Id { get; set; }
        [DataMember(Name = "CountryName")]
        public string Name { get; set; } = default!;
    }


    [DataContract]
    class Parent : IUnique<int>
    {
        [AutoIncrement]
        [DataMember]
        public int Id { get; set; }
        [DataMember(Name = "ParentName")]
        public string Name { get; set; } = default!;

        [DataMember]
        [ForeignKey(OnDelete = ForeignKeyDelete.Cascade)]
        public Child[] Childrens { get; set; } = default!;
    }

    [DataContract]
    class Child : IUnique<long>
    {
        [DataMember]
        [AutoIncrement]
        public long Id { get; set; }

        [DataMember, ForeignKey(typeof(Parent), OnDelete = ForeignKeyDelete.Cascade)]
        public int ParentId { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;
    }

    [DataContract]
    class Parent2 : IUnique<int>
    {
        [AutoIncrement]
        [DataMember]
        public int Id { get; set; }
        [DataMember(Name = "ParentName")]
        public string Name { get; set; } = default!;

        [DataMember]
        [ForeignKey]
        public Child2[]? Childrens { get; set; }
    }


    [DataContract]
    class Child2 : IUnique<long>
    {
        [DataMember]
        [AutoIncrement]
        public long Id { get; set; }

        [DataMember, ForeignKey(typeof(Parent2),
            OnDelete = ForeignKeyDelete.Cascade)]
        public Parent2? Parent { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;
    }

    [DataContract]
    class User2 : IUnique<int>
    {
        [AutoIncrement]
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember]
        [ForeignKey(typeof(UserGroup2), typeof(UserToUserGroup))]
        public UserGroup2[] Groups { get; set; } = default!;
    }

    [DataContract]
    class UserToUserGroup
    {
        [DataMember]
        [ForeignKey(typeof(User2), OnDelete = ForeignKeyDelete.Cascade)]
        public int UserId { get; set; }

        [DataMember]
        [ForeignKey(typeof(UserGroup2), OnDelete = ForeignKeyDelete.Cascade)]
        public int GroupId { get; set; }
    }

    [DataContract]
    class UserGroup2 : IUnique<int>
    {
        [DataMember]
        [AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember]
        [ForeignKey(typeof(User2), typeof(UserToUserGroup))]
        public User2[]? Users { get; set; }
    }

    [DataContract]
    class Parameter2 : IUnique<int>
    {
        [DataMember]
        [AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember]
        public string Value { get; set; } = default!;

        [DataMember, ForeignKey(typeof(Device2))]
        public int DeviceID { get; set; }
    }

    [DataContract]
    class Device2 : IUnique<int>
    {
        [DataMember]
        [AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember(Name = "DeviceID"), ForeignKey]
        public Parameter2[]? Parameters { get; set; }
    }

    [DataContract(Name = "Property3"), Alias("P")]
    class Property3 : IUnique<int>
    {
        [DataMember]
        [AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;
    }

    [DataContract, Alias("DP")]
    class DeviceProperty : Property3
    {
        [DataMember, ForeignKey(typeof(Device3))]
        public int Device { get; set; }

    }

    [DataContract, Alias("DGP")]
    class DeviceGroupProperty : Property3
    {
        [DataMember, ForeignKey]
        public DeviceGroup3 DeviceGroup { get; set; } = default!;
    }

    [DataContract, Alias("D")]
    class Device3 : IUnique<int>
    {
        [DataMember]
        //[AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;


        [DataMember, ForeignKey]
        public DeviceProperty[]? Properties { get; set; }

        [DataMember, ForeignKey(typeof(DeviceGroup3))]
        public int DeviceGroup { get; set; }

    }

    [DataContract, Alias("DG")]
    class DeviceGroup3 : IUnique<int>
    {
        [DataMember]
        [AutoIncrement]
        public int Id { get; set; }

        [DataMember]
        public string Name { get; set; } = default!;

        [DataMember, ForeignKey]
        public Device3[] Devices { get; set; } = default!;

        [DataMember, ForeignKey]
        public DeviceGroupProperty[] Properties { get; set; } = default!;

    }

    [DataContract]
    class GuidTestClass : IUnique<Guid>
    {
        [DefaultValue(DefaultValueKind.NewGuid)]
        [DataMember()]
        public Guid Id { get; set; }

        [DataMember()]
        [DefaultValue(null)]
        public DateTime Time { get; set; }

        [DataMember()]
        public String Text { get; set; } = default!;

        [DataMember(Name = "SimpleText")]
        [DefaultValue("")]
        public String Text2 { get; set; } = default!;

        [DataMember()]
        [DefaultValue(null)]
        public String Text3 { get; set; } = default!;

        [DataMember()]
        public String Text4 { get; set; } = default!;

        [DataMember()]
        public bool BooleanTest { get; set; }
    }

    class NullableTestClass : IUnique<Guid>
    {
        public Guid Id { get; set; }

        [IsRequired]
        [DefaultValue(true)]
        public bool? Active { get; set; }
        public string Text { get; set; } = default!;
    }
}
