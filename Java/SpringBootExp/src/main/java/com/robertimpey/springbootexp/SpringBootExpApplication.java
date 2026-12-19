package com.robertimpey.springbootexp;

import jakarta.annotation.Nonnull;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.ExitCodeGenerator;
import org.springframework.context.ConfigurableApplicationContext;
import picocli.CommandLine;

@SpringBootApplication
public class SpringBootExpApplication implements ApplicationRunner, ExitCodeGenerator {
    private int exitCode;

    public static void main(String[] args) {
        ConfigurableApplicationContext context =
                SpringApplication.run(SpringBootExpApplication.class, args);
        int code = SpringApplication.exit(context);
        if (code != 0) {
            System.exit(code);
        }
    }

    @Override
    public void run(@Nonnull ApplicationArguments args) throws Exception {
        exitCode = new CommandLine(new SubcommandsClasses()).execute(args.getSourceArgs());
    }

    @Override
    public int getExitCode() {
        return exitCode;
    }
}
