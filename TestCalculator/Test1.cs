using System;
using System.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalcClassBr;

namespace TestCalc
{
    [TestClass]
    public class UnitTest1
    {
        private const string ConnectionString =
            @"Data Source=DESKTOP-29JA415\SQLEXPRESS;Initial Catalog=CalculatorTestsDB;Integrated Security=True;TrustServerCertificate=True;";

        [TestMethod]
        public void Mod_TestDataFromSql()
        {
            using (SqlConnection connection =
                   new SqlConnection(ConnectionString))
            {
                connection.Open();

                string sql = "SELECT A, B, ExpectedResult, ExpectedException FROM ModTestCases";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        long a = reader.GetInt64(0);
                        long b = reader.GetInt64(1);

                        if (!reader.IsDBNull(3))
                        {
                            string expectedException =
                                reader.GetString(3);

                            if (expectedException ==
                                "DivideByZeroException")
                            {
                                Assert.ThrowsException<
                                    DivideByZeroException>(
                                    () => CalcClass.Mod(a, b));
                            }
                            else if (expectedException ==
                                     "ArgumentOutOfRangeException")
                            {
                                Assert.ThrowsException<
                                    ArgumentOutOfRangeException>(
                                    () => CalcClass.Mod(a, b));
                            }
                        }
                        else
                        {
                            int expected = reader.GetInt32(2);
                            int actual = CalcClass.Mod(a, b);

                            Assert.AreEqual(
                                expected,
                                actual,
                                $"Помилка для A={a}, B={b}");
                        }
                    }
                }
            }
        }
    }
}