# Kafka explained for this prototype

## What is Kafka?

Kafka is a distributed event streaming platform. Producers append events to topics, and consumers read at their own pace using offsets.

## Topic

A topic is a named stream of immutable records.
In this prototype, main topic: `charging.sessions.completed`.

## Partition

A partition is an ordered log shard inside a topic.
Ordering is guaranteed within a partition, not across all partitions.
Using `CpoId` as key keeps same CPO events co-located.

## Consumer group

Consumers in the same group share partitions; each message is handled by one member in that group.
Different groups each receive the full stream.

Here we purposely use **three groups** so finance capabilities evolve independently.

## Queue vs Kafka stream

Traditional queue: one message usually consumed once overall.
Kafka stream: multiple independent apps/groups can consume the same event history.

## RabbitMQ conceptual difference

RabbitMQ is broker/queue-centric with routing and ack semantics optimized for task/work queues.
Kafka is append-log-centric and designed for durable replayable streams and event history.

Both are useful; this scenario emphasizes Kafka because multiple financial projections subscribe independently and may replay from offsets.
