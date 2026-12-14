// // Copyright 2022 Mindbox Ltd
// //
// // Licensed under the Apache License, Version 2.0 (the "License");
// // you may not use this file except in compliance with the License.
// // You may obtain a copy of the License at
// //
// //     http://www.apache.org/licenses/LICENSE-2.0
// //
// // Unless required by applicable law or agreed to in writing, software
// // distributed under the License is distributed on an "AS IS" BASIS,
// // WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// // See the License for the specific language governing permissions and
// // limitations under the License.

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Mindbox.Quokka.Tests
{
	[TestClass]
	public class RenderArithmeticOutputDecimalTests
	{
		[TestMethod]
		public void Render_ArithmeticOutput_InexactDecimalConstant()
		{
			var template = new Template("${ 0.6 }");

			var result = template.Render(
				new CompositeModelValue());

			Assert.AreEqual("0.6", result);
		}

		[TestMethod]
		public void Render_ArithmeticOutput_InexactSum_HasNoTrailingZero()
		{
			var template = new Template("${ 0.01 + 0.09 }");

			var result = template.Render(
				new CompositeModelValue());

			Assert.AreEqual("0.1", result);
		}

		[TestMethod]
		public void Render_ArithmeticOutput_ProductAtMidpoint_RoundsHalfToEven()
		{
			var template = new Template("${ 0.05 * 0.9 }");

			var result = template.Render(
				new CompositeModelValue());

			Assert.AreEqual("0.04", result);
		}

		[TestMethod]
		public void Render_ArithmeticOutput_DiscountedPriceAtMidpoint_RoundsHalfToEven()
		{
			var template = new Template("${ Price * 0.95 }");

			var result = template.Render(
				new CompositeModelValue(
					new ModelField("Price", 2.10m)));

			Assert.AreEqual("2.00", result);
		}
	}
}
