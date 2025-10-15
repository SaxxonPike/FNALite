using Microsoft.Xna.Framework;

namespace FNA.Test;

public class MyGame : Game
{
	public MyGame()
	{
		// ReSharper disable once ObjectCreationAsStatement
		new GraphicsDeviceManager(this);
	}
}
