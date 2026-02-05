namespace Fifteen
{
    internal class GridRandomizer
    {
        private static int[][] _possibleDirections = [
            [-1, 0],
            [1, 0],
            [0, 1],
            [0, -1]
        ];

        public static void RandomizeGrid(Grid grid, int numOfSteps)
        {
            Random rand = new();

            for (int i = 0; i < numOfSteps; i++)
            {
                grid.MoveTargetPointer(_possibleDirections[rand.Next(4)]);
            }
        }
    }
}
