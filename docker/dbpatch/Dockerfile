FROM mcr.microsoft.com/mssql-tools:latest

WORKDIR /workspace

# mssql-tools image 的 PATH 在某些情境下可能為空或不含 sqlcmd；在 runner 這裡明確補上。
ENV PATH="/opt/mssql-tools/bin:/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin"

COPY scripts/ /scripts/

ENTRYPOINT ["/bin/bash", "/scripts/run.sh"]
