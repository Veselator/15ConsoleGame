namespace Fifteen
{
    internal class Piece
    {
        private int _id;
        public int ID => _id;

        public int Position;

        private bool _isTarget;
        public bool IsTarget => _isTarget;
        public bool DoesFitCorrectly => _id == Position || IsTarget;

        public string View => ToString();

        public Piece(int pos, bool isTarget = false)
        {
            _id = pos;
            Position = pos;
            _isTarget = isTarget;
        }

        public override string ToString()
        {
            return (_id + 1).ToString();
            //if (IsTarget) return $"\x1b[38;2;87;106;255m{SpecialCharacter,2}\x1b[0m";
            //else if (DoesFitCorrectly) return $"\x1b[38;2;0;255;0m{_id + 1,2}\x1b[0m";
            //else return $"\x1b[38;2;180;0;0m{_id + 1, 2}\x1b[0m";
        }
    }
}
