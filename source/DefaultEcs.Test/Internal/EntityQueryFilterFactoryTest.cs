using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NFluent;
using Xunit;

namespace DefaultEcs.Test.Internal
{
    public sealed class EntityQueryFilterFactoryTest
    {
        #region Fields

        private static readonly Type _componentEnumType = typeof(World).Assembly.GetType("DefaultEcs.Internal.ComponentEnum", throwOnError: true);
        private static readonly FieldInfo _bitArray = _componentEnumType.GetField("_bitArray", BindingFlags.NonPublic | BindingFlags.Instance);
        private static readonly MethodInfo _getFilter = typeof(World).Assembly
            .GetType("DefaultEcs.Internal.EntityQueryFilterFactory", throwOnError: true)
            .GetMethod("GetFilter", BindingFlags.Public | BindingFlags.Static);

        #endregion

        #region Methods

        private static object CreateEnum(params uint[] bits)
        {
            object componentEnum = Activator.CreateInstance(_componentEnumType);
            if (bits.Length > 0)
            {
                _bitArray.SetValue(componentEnum, bits);
            }

            return componentEnum;
        }

        private static IList CreateEnumList(params object[] componentEnums)
        {
            IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(_componentEnumType));
            foreach (object componentEnum in componentEnums)
            {
                list.Add(componentEnum);
            }

            return list;
        }

        private static Delegate GetFilter(object withFilter, object withoutFilter, IList withEitherFilters, IList withoutEitherFilters)
            => (Delegate)_getFilter.Invoke(null, new object[] { withFilter, withoutFilter, withEitherFilters, withoutEitherFilters });

        private static bool Matches(Delegate filter, object componentEnum) => (bool)filter.DynamicInvoke(componentEnum);

        #endregion

        #region Tests

        [Fact]
        public void GetFilter_Should_return_different_filter_When_with_either_and_without_use_same_component_mask()
        {
            Delegate withEitherFilter = GetFilter(
                CreateEnum(0x3u),
                CreateEnum(),
                CreateEnumList(CreateEnum(0x00200020u)),
                null);
            Delegate withoutFilter = GetFilter(
                CreateEnum(0x3u),
                CreateEnum(0x00200020u),
                null,
                null);

            object withComponent = CreateEnum(0x23u);
            object withoutComponent = CreateEnum(0x3u);

            Check.That(Matches(withEitherFilter, withComponent)).IsTrue();
            Check.That(Matches(withEitherFilter, withoutComponent)).IsFalse();
            Check.That(Matches(withoutFilter, withComponent)).IsFalse();
            Check.That(Matches(withoutFilter, withoutComponent)).IsTrue();
        }

        [Fact]
        public void GetFilter_Should_return_different_filter_When_either_groups_are_split_differently()
        {
            object g1 = CreateEnum(0x4u);
            object g2 = CreateEnum(0x8u);
            object g3 = CreateEnum(0x10u);

            Delegate bothEither = GetFilter(
                CreateEnum(0x3u),
                CreateEnum(),
                CreateEnumList(g1, g2),
                CreateEnumList(g3));
            Delegate oneEither = GetFilter(
                CreateEnum(0x3u),
                CreateEnum(),
                CreateEnumList(g1),
                CreateEnumList(g2, g3));

            object withG1AndG2 = CreateEnum(0xFu);
            object withG1Only = CreateEnum(0x7u);

            Check.That(Matches(bothEither, withG1AndG2)).IsTrue();
            Check.That(Matches(oneEither, withG1AndG2)).IsFalse();
            Check.That(Matches(bothEither, withG1Only)).IsFalse();
            Check.That(Matches(oneEither, withG1Only)).IsTrue();
        }

        #endregion
    }
}
