namespace Infrastructure
{
    public static class InputExtensions
    {
        public static InputSnapshot GetInputSnapshot(this GameInput gameInput)
        {
            return new InputSnapshot
            {
                MoveX = gameInput.MoveInput.x, 
                MoveY = gameInput.MoveInput.y, 
                Crouch = gameInput.Crouch, 
                Sprint = gameInput.Sprint
            };
        }
    }
}