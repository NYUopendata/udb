FROM mcr.microsoft.com/mssql-tools:latest

WORKDIR /workspace

# Keep sqlcmd discoverable across mssql-tools image variants.
ENV PATH="/opt/mssql-tools/bin:/opt/mssql-tools18/bin:/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin"

COPY scripts/init.sh /scripts/init.sh

ENTRYPOINT ["/bin/bash", "/scripts/init.sh"]
