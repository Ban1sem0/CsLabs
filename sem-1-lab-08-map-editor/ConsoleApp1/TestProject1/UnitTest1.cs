
using NUnit.Framework;

public class MapTests
{
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        Map map = Map.Load("map.txt");

        MapSnapshot snapshot = map.CreateSnapshot();

        map.MovePlayer(new Position(2, 2));

        map.Restore(snapshot);

        Assert.That(
            map.Player.Position,
            Is.EqualTo(snapshot.PlayerPosition)
        );
    }

    [Test]
    public void MovePlayer_ChangesPosition()
    {
        Map map = new Map(10, 10);

        Position newPosition = new Position(3, 4);

        map.MovePlayer(newPosition);

        Assert.That(map.Player.Position, Is.EqualTo(newPosition));
    }
}
