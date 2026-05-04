using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Concurrency_Sim.Engine.Engine.Strategies;
using Concurrency_Sim.Engine.Stratgies;

namespace Concurrency_Sim.Engine.Engine;

public class StrategyFactory
{

    public static IExecutionStrategy Create(ExecutionStrategies strategy)
    {
        switch (strategy){

            case ExecutionStrategies.Sequential:
                return new SequentialStrategy() ;

            case ExecutionStrategies.UnboundedParallel:
                return new UnboundedParallelStrategy();
            

            case ExecutionStrategies.Bounded:
                return new BoundedParallelStrategy();


             default : 
            throw new InvalidOperationException() ;

        }

    }
    
}
