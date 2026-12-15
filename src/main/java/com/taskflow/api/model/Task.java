package com.taskflow.api.model;

import lombok.*;
import org.springframework.cglib.core.Local;
import java.time.LocalDateTime;

@Data
@Builder
@NoArgsConstructor
@AllArgsConstructor
public class Task {
    private Long id;
    private String title;
    private String description;
    private Boolean completed;
    LocalDateTime createdAt;
    LocalDateTime updatedAt;

    public Task(String title, String description){
        this.title = title;
        this.description = description;
        this.completed = false;
        this.createdAt = LocalDateTime.now();
    }
}
