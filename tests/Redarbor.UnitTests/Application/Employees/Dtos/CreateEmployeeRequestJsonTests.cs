namespace Redarbor.UnitTests.Application.Employees.Dtos;

public class CreateEmployeeRequestJsonTests
{
    [Fact]
    public void Deserialize_accepts_the_exact_payload_format_from_the_exercise()
    {
        const string json = @"{
          ""CompanyId"": 1,
          ""CreatedOn"": ""2000-01-01 00:00:00"",
          ""DeletedOn"": ""2000-01-01 00:00:00"",
          ""Email"": ""test1@test.test.tmp"",
          ""Fax"": ""000.000.000"",
          ""Name"": ""test1"",
          ""Lastlogin"": ""2000-01-01 00:00:00"",
          ""Password"": ""test"",
          ""PortalId"": 1,
          ""RoleId"": 1,
          ""StatusId"": 1,
          ""Telephone"": ""000.000.000"",
          ""UpdatedOn"": ""2000-01-01 00:00:00"",
          ""Username"": ""test1""
        }";

        var options = new JsonSerializerOptions();
        JsonOptionsConfiguration.Configure(options);

        var result = JsonSerializer.Deserialize<CreateEmployeeRequest>(json, options);

        result.Should().NotBeNull();
        result!.CompanyId.Should().Be(1);
        result.CreatedOn.Should().Be(new DateTime(2000, 1, 1, 0, 0, 0));
        result.DeletedOn.Should().Be(new DateTime(2000, 1, 1, 0, 0, 0));
        result.Lastlogin.Should().Be(new DateTime(2000, 1, 1, 0, 0, 0));
        result.UpdatedOn.Should().Be(new DateTime(2000, 1, 1, 0, 0, 0));
        result.Email.Should().Be("test1@test.test.tmp");
        result.Username.Should().Be("test1");
    }
}
