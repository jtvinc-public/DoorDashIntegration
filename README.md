# DoorDashIntegration
API microservice acting as a vendor callback (DoorDash) delivery API. This function receives updates from DoorDash and for certain events, forwards as messages to the Messaging API for communciation to customers.

## Downstream Dependencies
* Messaging API

## Application Notes
* Type: Azure Func (Functions v4, isolated worker)
* Authentication: 
* Environment Configurations: Development, Production
* Gateways: 
* Required Infrastructure: Key Vault, Azure Storage (emulator for local)
* Runtime: .NET 10
* Architecture: Onion
* Database: none

## Build/Run Notes
none
