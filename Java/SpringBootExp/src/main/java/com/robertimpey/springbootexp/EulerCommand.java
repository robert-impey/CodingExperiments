package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "euler", mixinStandardHelpOptions = true, description = "Run a legacy Project Euler experiment (1-3; 3 is empty)")
public class EulerCommand implements Callable<Integer> {
    @Override
    public Integer call() throws Exception {
        switch (problem) {
            case 1 -> com.robertimpey.springbootexp.projecteuler.Euler1.main(new String[0]);
            case 2 -> com.robertimpey.springbootexp.projecteuler.Euler2.main(new String[0]);
            case 3 -> com.robertimpey.springbootexp.projecteuler.Euler3.main(new String[0]);
            default -> throw new picocli.CommandLine.ParameterException(spec.commandLine(), "Unsupported Euler problem: " + problem);
        }
        return 0;
    }

    @picocli.CommandLine.Parameters(index = "0", paramLabel = "PROBLEM", description = "Problem number: 1, 2, or 3")
    private int problem;
    
    @picocli.CommandLine.Spec
    private picocli.CommandLine.Model.CommandSpec spec;
}
