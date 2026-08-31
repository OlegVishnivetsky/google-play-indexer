# Google Play Search Indexer

Experimental .NET console application for exploring and parsing Google Play search results through an undocumented internal RPC endpoint.

Built as a technical exercise in HTTP request analysis, nested JSON parsing, and reverse-engineering web application network traffic.

> This project is intended for educational and portfolio purposes. It uses an undocumented Google Play endpoint that may change or stop working at any time. It is not affiliated with or endorsed by Google.

Console app that returns the ordered list of package names from
Google Play search, by reproducing the internal batchexecute API call.

## Usage
    dotnet run -- <keyword> <country>
    dotnet run -- poker us
    Run from your IDE with or without command-line arguments.
