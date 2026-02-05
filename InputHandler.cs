namespace Fifteen
{
    internal class InputHandler
    {
        // In: what user typed
        // Out: execute action

        private Stack<MoveCommand> _commands; // Нарушение SRP?
        public int NumOfSteps => _commands.Count + 1;

        private MoveCommand _moveTop;
        private MoveCommand _moveRight;
        private MoveCommand _moveBottom;
        private MoveCommand _moveLeft;

        public InputHandler(Grid g)
        {
            _commands = new Stack<MoveCommand>();

            _moveTop = new MoveCommand(g, 0, -1);
            _moveRight = new MoveCommand(g, 1, 0);
            _moveBottom = new MoveCommand(g, 0, 1);
            _moveLeft = new MoveCommand(g, -1, 0);
        }
        
        public void Handle(InputActionType iat)
        {
            if (iat == InputActionType.None) return;
            if (iat == InputActionType.Undo)
            {
                if (_commands.Count == 0) return;
                _commands.Pop().Undo();
                return;
            }

            _commands.Push(GetCommand(iat).Do());
        }

        private MoveCommand GetCommand(InputActionType iat)
        {
            switch (iat)
            {
                case InputActionType.Top:
                    return _moveTop;
                case InputActionType.Right:
                    return _moveRight;
                case InputActionType.Bottom:
                    return _moveBottom;
                default:
                case InputActionType.Left:
                    return _moveLeft;
            }
        }
    }

    public enum InputActionType
    {
        Top,
        Right,
        Bottom,
        Left,
        Undo,
        None
    }
}
