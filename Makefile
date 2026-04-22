.PHONY: up down run test seed

up:
	docker compose up -d

down:
	docker compose down -v

run:
	dotnet run --project src/Monta.FinancialServices.Api

test:
	dotnet test

seed:
	bash scripts/seed-demo.sh
