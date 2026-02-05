namespace Fifteen
{
    internal class MoveCommand
    {
        private Grid _g;
        private int _dirX, _dirY;

        public MoveCommand(Grid g, int dirX = 0, int dirY = 0)
        {
            _g = g;
            _dirX = dirX;
            _dirY = dirY;
        }

        public MoveCommand Do()
        {
            _g.MoveTargetPointer(_dirX, _dirY);
            return this;
        }

        public MoveCommand Undo()
        {
            _g.MoveTargetPointer(-_dirX, -_dirY);
            return this;
        }
    }
}
