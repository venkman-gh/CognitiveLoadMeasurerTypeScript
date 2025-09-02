using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognitiveLoadMeasurer.Presentation.Services.Interfaces
{
    public interface IAnimationService
    {
        void StartOrbitAnimation(Image img, double speed, bool clockwise, double rowHeight, int col, int row);
        void StartRotationAnimation(Image img, double speed, bool clockwise);
        void StopAnimation(Image img);
        void StopAllAnimations();
    }
}
