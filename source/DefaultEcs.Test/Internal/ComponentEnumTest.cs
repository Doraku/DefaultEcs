using System;
using System.Reflection;
using NFluent;
using Xunit;

namespace DefaultEcs.Test.Internal
{
    public sealed class ComponentEnumTest
    {
        #region Fields

        private static readonly Type _componentEnumType = typeof(World).Assembly.GetType("DefaultEcs.Internal.ComponentEnum", throwOnError: true);
        private static readonly FieldInfo _bitArray = _componentEnumType.GetField("_bitArray", BindingFlags.NonPublic | BindingFlags.Instance);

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

        #endregion

        #region Tests

        [Fact]
        public void ToString_Should_not_contain_filter_key_separators()
        {
            string rendering = CreateEnum(0x00200020u, 0x0020007Cu).ToString();

            Check.That(rendering).Not.Contains("|");
            Check.That(rendering).Not.Contains(",");
            Check.That(rendering).Not.Contains(" ");
            Check.That(rendering).Not.Contains("\0");
        }

        [Fact]
        public void ToString_Should_return_same_value_When_trailing_words_are_empty()
        {
            Check.That(CreateEnum(0x4u, 0x0u).ToString()).IsEqualTo(CreateEnum(0x4u).ToString());
        }

        #endregion
    }
}
