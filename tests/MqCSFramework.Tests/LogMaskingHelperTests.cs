namespace MqCSFramework.Tests;

public class LogMaskingHelperTests
{
    [Fact]
    public void Mask_NullOrEmptyInput_ReturnsOriginal()
    {
        var resultNull = LogMaskingHelper.Mask(null, new HashSet<string> { "password" });
        Assert.Equal(string.Empty, resultNull);

        var resultEmpty = LogMaskingHelper.Mask("", new HashSet<string> { "password" });
        Assert.Equal(string.Empty, resultEmpty);
    }

    [Fact]
    public void Mask_NullOrEmptyFieldSet_ReturnsOriginalJson()
    {
        var json = """{"username":"alice","password":"secret123"}""";
        var result = LogMaskingHelper.Mask(json, null);
        Assert.Equal(json, result);
    }

    [Fact]
    public void Mask_FlatObject_MasksMatchingFieldCaseInsensitively()
    {
        var json = """{"username":"alice","Password":"secret123","token":"xyz"}""";
        var maskedFields = LogMaskingHelper.BuildFieldSet(["password", "token"]);

        var result = LogMaskingHelper.Mask(json, maskedFields);

        Assert.Contains("\"username\":\"alice\"", result);
        Assert.Contains("\"Password\":\"***MASKED***\"", result);
        Assert.Contains("\"token\":\"***MASKED***\"", result);
        Assert.DoesNotContain("secret123", result);
        Assert.DoesNotContain("xyz", result);
    }

    [Fact]
    public void Mask_NestedObjectAndArray_RecursivelyMasksSensitiveFields()
    {
        var json = """
        {
            "customer": {
                "name": "Bob",
                "creditCard": "1234-5678-9012-3456"
            },
            "transactions": [
                { "id": 1, "cvv": "123" },
                { "id": 2, "cvv": "456" }
            ]
        }
        """;

        var maskedFields = LogMaskingHelper.BuildFieldSet(["creditCard", "cvv"]);
        var result = LogMaskingHelper.Mask(json, maskedFields);

        Assert.Contains("\"name\":\"Bob\"", result);
        Assert.Contains("\"creditCard\":\"***MASKED***\"", result);
        Assert.Contains("\"cvv\":\"***MASKED***\"", result);
        Assert.DoesNotContain("1234-5678-9012-3456", result);
        Assert.DoesNotContain("123", result);
        Assert.DoesNotContain("456", result);
    }
}
