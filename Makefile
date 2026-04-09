.PHONY: help build restore test clean run-hello run-data

.DEFAULT_GOAL := help

SLN := Flou.slnx

help: ## Show this help
        @grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) \
                | awk 'BEGIN {FS = ":.*?## "}; {printf "\033[36m%-10s\033[0m %s\n", $$1, $$2}'

restore: ## Restore NuGet packages
	dotnet restore $(SLN)

build: ## Build the solution
	dotnet build $(SLN)

test: ## Run tests
	dotnet test $(SLN)

clean: ## Remove build artifacts (bin/obj)
	dotnet clean $(SLN)

run-hello: ## Run the HelloWorld example
	dotnet run --project examples/HelloWorldExample/HelloWorldExample.csproj

run-data: ## Run the DataProcessing example
	dotnet run --project examples/DataProcessingExample/DataProcessingExample.csproj
