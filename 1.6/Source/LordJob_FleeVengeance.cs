using Verse.AI;
using Verse.AI.Group;

namespace Vengeance
{
    public class LordJob_FleeVengeance : LordJob
    {
        public override StateGraph CreateGraph()
        {
            var stateGraph = new StateGraph();
            var lordToil = new LordToil_ExitMap(LocomotionUrgency.Sprint, true, true);
            lordToil.useAvoidGrid = true;
            stateGraph.AddToil(lordToil);
            return stateGraph;
        }
    }
}
