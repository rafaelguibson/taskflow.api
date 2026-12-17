package com.taskflow.api.service;

import com.taskflow.api.model.Task;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

@Service
public class TaskService {

    private final List<Task> tasks = new ArrayList<>();
    private Long nextId = 1L;

    public List<Task> findAll() {
        return tasks;
    }

    public Optional<Task> findById(Long id) {
        return tasks.stream()
                .filter(task -> task.getId().equals(id))
                .findFirst();
    }

    public Task create(Task task) {
        task.setId(nextId++);
        task.setCompleted(false);
        task.setCreatedAt(LocalDateTime.now());
        tasks.add(task);
        return task;
    }
}
