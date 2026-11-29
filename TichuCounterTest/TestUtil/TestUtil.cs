using System.Net.Http;
using System.Text;

namespace TichuCounterTest.TestUtil;

public static class TestUtil
{
    public const string ExpectedDateTimeFormat = @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(.\d{1,7})?(?:Z|\+00:00)$";
    public const string ExpectedODataDateTimeFormat = @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(.\d{1,7})?Z$";

    public static StringContent CreateJsonContent(string rawJson)
    {
        return new StringContent(rawJson, Encoding.UTF8, "application/json");
    }
}
