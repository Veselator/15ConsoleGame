namespace Fifteen
{
    internal class Grid
    {
        private Piece[][] _matrix;
        public Piece this[int x, int y] => _matrix[y][x];

        private int _size;
        public int Size => _size;
        private int[] _targetPos;

        public Grid() : this(4)
        {
            
        }

        public Grid(int size)
        {
            _size = size;
            InitGrid();
        }

        public bool IsWin()
        {
            for (int y = 0; y < _size; y++)
            {
                for (int x = 0; x < _size; x++)
                {
                    if (!_matrix[y][x].DoesFitCorrectly) return false;
                }
            }

            return true;
        }

        public void MoveTargetPointer(int[] dir)
        {
            MoveTargetPointer(dir[0], dir[1]);
        }

        public void MoveTargetPointer(int xDir, int yDir)
        {
            if (_targetPos[0] + xDir < 0 || _targetPos[0] + xDir >= Size ||
                _targetPos[1] + yDir < 0 || _targetPos[1] + yDir >= Size)
                return;

            int[] newPos = [_targetPos[0] + xDir, _targetPos[1] + yDir];
            Piece tempPiece = _matrix[newPos[1]][newPos[0]];

            _matrix[newPos[1]][newPos[0]] = _matrix[_targetPos[1]][_targetPos[0]];
            _matrix[newPos[1]][newPos[0]].Position = tempPiece.Position;

            _matrix[_targetPos[1]][_targetPos[0]] = tempPiece;
            _matrix[_targetPos[1]][_targetPos[0]].Position = _targetPos[0] + _targetPos[1] * Size;

            _targetPos = newPos;
        }

        private void InitGrid()
        {
            _matrix = new Piece[_size][];
            _targetPos = [_size - 1, _size - 1];

            for (int y = 0; y < _size; y++)
            {
                _matrix[y] = new Piece[_size];
                for(int x = 0; x < _size; x++)
                {
                    _matrix[y][x] = new Piece(x + y * _size, x == _size - 1 && y == _size - 1);
                }
            }
        }
    }
}
