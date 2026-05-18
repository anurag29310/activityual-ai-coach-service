---

# 1. Activityual AI Coach Service README

```md
# Activityual AI Coach Service

## Overview

The AI Coach Service provides conversational AI coaching using user activity history.

Features:
- AI Habit Coaching
- Personalized Guidance
- Retrieval Augmented Generation (RAG)
- Embedding Pipeline
- Activity Pattern Analysis

---

## Tech Stack

- ASP.NET Core Web API
- Ollama
- Chroma / FAISS
- RabbitMQ
- Docker
- Kubernetes

---

## GitHub Repository

https://github.com/anurag29310/activityual-ai-coach-service

---

## API Endpoint

### Ask Coach

POST /api/Coach/askCoach

Request:

```json
{
  "userId": "guid",
  "question": "Why do I keep missing my workout?"
}
````

---

## RAG Workflow

1. User asks a question.
2. Activity logs are converted into embeddings.
3. Relevant embeddings are retrieved.
4. Context is sent to Ollama.
5. AI response is generated.

---

## Embedding Pipeline

Triggered whenever:

* Activity completed
* Activity missed
* Tracking updated

RabbitMQ events are consumed and converted into vector embeddings.

---

## Run Locally

```bash
 git clone https://github.com/anurag29310/activityual-ai-coach-service
 cd activityual-ai-coach-service
 dotnet restore
 dotnet run
```

---

## Docker Build

```bash
 docker build -t activityual-ai-coach-service .
```

---

## Features

* Conversational AI
* Local LLM Integration
* Vector Search
* RAG Architecture
* RabbitMQ Consumer

````
