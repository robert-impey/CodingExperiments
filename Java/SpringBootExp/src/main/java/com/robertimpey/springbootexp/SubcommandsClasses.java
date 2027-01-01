package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;
import com.robertimpey.springbootexp.exponentials.ExponentialsCommand;
import com.robertimpey.springbootexp.farmyardpolymorphism.FarmyardPolymorphismCommand;

@Command(name = "subcommands", subcommands = {
    FiveLCommand.class,
    BinarySearchCommand.class,
    TreeSortCommand.class,
    GcdCommand.class,
    SumIf357Command.class,
    TwelveDaysOfChristmasCommand.class,
    DifferencingCommand.class,
    DecimalToBinaryCommand.class,
    MicawberCommand.class,
    SumCommand.class,
    SwitchVsIfCommand.class,
    BlockingQueueCommand.class,
    ConcurrentIncrDecrCommand.class,
    ExponentialsCommand.class,
    FarmyardPolymorphismCommand.class,
    StringDecoratorDemoCommand.class,
    EulerCommand.class
}, mixinStandardHelpOptions = true, description = "Subcommands for Java Experiments.")
public class SubcommandsClasses implements Callable<Integer> {
    @Override
    public Integer call() throws Exception {
        System.out.println("Subcommand needed: 'fivel', 'binary-search', 'tree-sort', 'gcd', 'sum-if-357', 'twelve-days-of-christmas', 'differencing', 'decimal-to-binary', 'micawber', 'sum', 'switch-vs-if', 'blocking-queue', 'concurrent-incr-decr', 'exponentials', 'farmyard-polymorphism', 'string-decorator-demo', 'euler'");
        return 0;
    }
}
