package com.taskflow.api.config;

import com.taskflow.api.model.Task;
import com.taskflow.api.service.TaskService;
import org.springframework.boot.CommandLineRunner;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class DataMockConfig {

    @Bean
    public CommandLineRunner carregarDadosMock(TaskService taskService) {
        return args -> {
            taskService.create(Task.builder()
                    .title("Estudar Spring Boot")
                    .description("Revisar anotações REST e ResponseEntity")
                    .completed(true)
                    .build());

            taskService.create(Task.builder()
                    .title("Criar endpoints GET e POST")
                    .description("Testar requisições no Postman")
                    .completed(false)
                    .build());

            taskService.create(Task.builder()
                    .title("Implementar filtro por status")
                    .description("Filtrar tarefas concluídas e pendentes")
                    .completed(false)
                    .build());
        };
    }
}
