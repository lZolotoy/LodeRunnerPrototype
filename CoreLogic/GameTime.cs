
namespace CoreLogic
{
    public class GameTime
    {
        public float TimeScale
        {
            get { return timeScale_; }
            set { timeScale_ = value; }
        }

        public float DeltaTime
        {
            get { return deltaTime_ * timeScale_; }
            set { deltaTime_ = value; }
        }

        public float DeltaTimeUnscaled
        {
            get { return deltaTime_; }
        }

        public float TotalTimeElapsed
        {
            get;
            private set;
        }

        public GameTime() 
        { 
        }

        public void Update(float deltaTime, float totalTimeelapsed)
        {
            deltaTime_ = deltaTime;
            TotalTimeElapsed = totalTimeelapsed;
        }

        private float deltaTime_ = 0f;
        private float timeScale_ = 1f;
    }
}
