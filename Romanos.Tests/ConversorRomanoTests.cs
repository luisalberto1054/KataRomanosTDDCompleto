using Microsoft.VisualStudio.TestTools.UnitTesting; using Romanos;
namespace Romanos.Tests;
[TestClass] public class ConversorRomanoTests{
[TestMethod] public void T1()=>Assert.AreEqual("I",ConversorRomano.NaturalARomano(1));
[TestMethod] public void T2()=>Assert.AreEqual("IV",ConversorRomano.NaturalARomano(4));
[TestMethod] public void T3()=>Assert.AreEqual("IX",ConversorRomano.NaturalARomano(9));
[TestMethod] public void T4()=>Assert.AreEqual(1,ConversorRomano.RomanoANatural("I"));
[TestMethod] public void T5()=>Assert.AreEqual(4,ConversorRomano.RomanoANatural("IV"));
[TestMethod] public void T6()=>Assert.AreEqual(9,ConversorRomano.RomanoANatural("IX"));
[TestMethod] public void T7()=>Assert.AreEqual(25,ConversorRomano.RomanoANatural("XXV"));
[TestMethod] public void T8()=>Assert.AreEqual(1994,ConversorRomano.RomanoANatural("MCMXCIV"));
}