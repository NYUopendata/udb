FROM mcr.microsoft.com/mssql-tools:latest

WORKDIR /workspace

COPY scripts/ /scripts/

ENTRYPOINT ["/bin/bash", "/scripts/run.sh"]
