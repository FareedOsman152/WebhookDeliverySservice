using Application.Shippers;

namespace UnitTests.Shippers;

public class ShipperInMemoryDtoTests
{
    private static ShipperInMemoryDto CreateDto() => new(Guid.NewGuid(), "https://shipper.test/webhook");

    [Fact]
    public void UpdateReadyOn_DefaultDate_ThrowsArgumentException()
    {
        var dto = CreateDto();

        var ex = Assert.Throws<ArgumentException>(() => dto.UpdateReadyOn(default));

        Assert.Equal("readyOn", ex.ParamName);
    }

    [Fact]
    public void UpdateReadyOn_UtcNow_ThrowsArgumentException()
    {
        var dto = CreateDto();

        var ex = Assert.Throws<ArgumentException>(() => dto.UpdateReadyOn(DateTime.UtcNow));

        Assert.Equal("readyOn", ex.ParamName);
    }

    [Fact]
    public void UpdateReadyOn_PastDate_ThrowsArgumentException()
    {
        var dto = CreateDto();

        var ex = Assert.Throws<ArgumentException>(() => dto.UpdateReadyOn(DateTime.UtcNow.AddMinutes(-1)));

        Assert.Equal("readyOn", ex.ParamName);
    }
}
