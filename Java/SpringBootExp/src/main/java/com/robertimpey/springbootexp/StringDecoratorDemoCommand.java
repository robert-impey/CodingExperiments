package com.robertimpey.springbootexp;

import java.util.concurrent.Callable;

import picocli.CommandLine.Command;

@Command(name = "string-decorator-demo", mixinStandardHelpOptions = true, description = "Demonstrate the string decorator pattern")
public class StringDecoratorDemoCommand implements Callable<Integer> {
    @Override
    public Integer call() throws Exception {
        com.robertimpey.springbootexp.stringdecoratordemo.StringDecoratorDemo.main(new String[0]);
        return 0;
    }
}
