FROM https://microsoft.com AS build
WORKDIR /src

COPY . .
RUN dotnet publish ExpensesModule/ExpensesModule.csproj -c Release -o /app/expenses
RUN dotnet publish ReportsModule/ReportsModule.csproj -c Release -o /app/reports

RUN cp ExpensesModule/expenses.db /app/expenses/expenses.db


FROM https://microsoft.com
WORKDIR /app

COPY --from=build /app/expenses ./expenses
COPY --from=build /app/reports ./reports

RUN printf '#!/bin/sh\n\
cd /app/expenses && ASPNETCORE_URLS="http://localhost:5024" dotnet ExpensesModule.dll &\n\
sleep 3\n\
cd /app/reports && ASPNETCORE_URLS="http://0.0.0:${PORT:-8080}" dotnet ReportsModule.dll\n' > /app/start.sh && chmod +x /app/start.sh

EXPOSE 8080
CMD ["/app/start.sh"]
