<!-- Generated from CK.Ng.Zorro.BackOffice.Demo.Builder/ckonf.jsonc: do not edit. -->
# The App 'CK.Ng.Zorro.BackOffice.$Demo'

Its run time configuration is `appsettings.json`; this document describes it from its content and its compile time choices.

## The projects

- The App: `../CK.Ng.Zorro.BackOffice.Demo.App`
- The Builder: `../CK.Ng.Zorro.BackOffice.Demo.Builder`

## The type set

The types of the Model packages that the App project references (its heads and what they bring).

## The configurable types by package

| Package | Configurable types |
|---|---|
| CK.AppIdentity | DevRunningStatus |
| CK.AppIdentity.Abstractions | AppIdentity |
| CK.AppIdentity.AuthCenter.Local | AuthCenter |
| CK.AppIdentity.AuthCenter.Password | Password |
| CK.AppIdentity.Cris | CrisChannel |
| CK.AppIdentity.HttpEndpoint | ForwardedHeaders, HttpEndpoint |
| CK.AppIdentity.KeyManagement | KeyManagement |
| CK.AppIdentity.PartyClient | PartyClient |
| CK.AppIdentity.TransportLayer | Transport |
| CK.Cris | Cris |
| CK.Cris.AspNet | Cris |
| CK.Cris.Executor | CrisExecutionHost |
| CK.SqlServer.Setup.Model | SqlServer |
| CK.TS.Angular | NgApp |
| CK.TS.AspNet.Clients | Hosting, StaticFiles |
| CK.TypeScript | TypeScript |

## The real objects

### Real object `SqlServer`

Package: `CK.SqlServer.Setup.Model`, type: `CK.Setup.SqlServerConfiguration`

| Key | Value |
|---|---|
| DefaultDatabaseConnectionString | `$SECRET:SqlServer:DefaultDatabaseConnectionString` (with a development default) |
| Databases | *(contains secrets)* *(default)* |
| GlobalResolution | `false` *(default)* |
| IgnoreMissingDependencyIsError | `false` *(default)* |

## The singletons

### Singleton `AppIdentity`

Package: `CK.AppIdentity.Abstractions`, type: `CK.AppIdentity.AppIdentityConfiguration`

| Key | Value |
|---|---|
| FullName | `Demo/$Host` |
| DomainName | *(none)* *(default)* |
| PartyName | *(none)* *(default)* |
| EnvironmentName | *(none)* *(default)* |
| Local | `{"PublicUrl":null,"Features":["AuthCenter","HttpEndpoint","PartyClient"]}` |
| Remotes | `{}` *(default)* |
| Tenants | `{}` *(default)* |
| StoreRootPath | *(none)* *(default)* |
| TrashBinRetention | `7.00:00:00` *(default)* |
| StrictConfigurationMode | *(none)* *(default)* |

### Singleton `Cris`

Package: `CK.Cris`, type: `CK.Cris.CrisConfiguration`

| Key | Value |
|---|---|
| Frontiers | *(none)* *(default)* |

### Singleton `CrisExecutionHost`

Package: `CK.Cris.Executor`, type: `CK.Cris.CrisExecutionHostConfiguration`

| Key | Value |
|---|---|
| ParallelRunnerCount | `1` *(default)* |

## The party '$Host'

- Full name: `Demo/$Host/#Dev`

### Feature `AuthCenter`

Package: `CK.AppIdentity.AuthCenter.Local`

Options: `Password`

### Feature `HttpEndpoint`

Package: `CK.AppIdentity.HttpEndpoint`

### Feature `PartyClient`

Package: `CK.AppIdentity.PartyClient`

## The client 'App' of '$Host'

### Client feature `TypeScript`

Package: `CK.TypeScript`

Build time:

| Key | Value |
|---|---|
| TargetProjectPath | *(none)* *(default)* |
| DefaultTypeScriptVersion | *(none)* *(default)* |
| IntegrationMode | `Inline` |
| InstallYarn | *(none)* *(default)* |
| GitIgnoreCKGenFolder | *(none)* *(default)* |
| AutoInstallJest | *(none)* *(default)* |
| EnableTSProjectReferences | *(none)* *(default)* |
| DefaultCulture | *(none)* *(default)* |
| ActiveCultures | `fr` |
| Barrels | *(none)* *(default)* |
| LibraryVersions | *(none)* *(default)* |
| IgnoreVersionsBound | *(none)* *(default)* |
| GenerateDocumentation | *(none)* *(default)* |
| Types | *(none)* *(default)* |
| ProjectPath | *(none)* *(default)* |
| Facts | `{}` *(default)* |

### Client feature `NgApp`

Package: `CK.TS.Angular`

Build time:

| Key | Value |
|---|---|
| RequestPath | `/` |
| DevServerPort | `4201` |

### Client feature `Hosting`

Package: `CK.TS.AspNet.Clients`

### Client feature `Cris`

Package: `CK.Cris.AspNet`

Build time:

| Key | Value |
|---|---|
| Frontier | `{"Types":["*, CK.IO.Authentication","*, CK.IO.Authentication.Basic"],"ExcludedTypes":["CK.IO.Authentication.IRemoteLoginCallbackCommand, CK.IO.Authentication"]}` |

## The Cris commands

### The commands

| Command | Exposure | Handler | Route |
|---|---|---|---|
| `CK.AppIdentity.Cris.IGetAcceptingRemotesQCommand` | Internal | `CK.AppIdentity.Cris.AcceptingRemotesHandler.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IGetKeyEventsQCommand` | Internal | `CK.AppIdentity.Cris.KeyEventsHandler.Handle` | `/.cris` |
| `CK.AppIdentity.Cris.IPartyRoutedCommand` | Internal | *not handled* | `/.cris` |
| `CK.Cris.AmbientValues.IAmbientValuesCollectCommand` | Public | `CK.Cris.AmbientValues.AmbientValuesService.GetValues` | `/.cris` |
| `CK.IO.Actor.IAddMemberToGroupCommand` | Public | `CK.DB.Actor.GroupTable.AddMemberAsync` | `/.cris` |
| `CK.IO.Actor.ICheckUserNameAvailabilityCommand` | Public | `CK.DB.Actor.UserTable.CheckUserNameAvailabilityAsync` | `/.cris` |
| `CK.IO.Actor.IClearMemberGroupsCommand` | Public | `CK.DB.Actor.UserTable.RemoveFromAllGroupsAsync` | `/.cris` |
| `CK.IO.Actor.ICreateGroupCommand` | Public | `CK.DB.Actor.GroupTable.CreateGroupAsync` | `/.cris` |
| `CK.IO.Actor.ICreateUserCommand` | Public | `CK.DB.Actor.UserTable.CreateUserAsync` | `/.cris` |
| `CK.IO.Actor.IDestroyGroupCommand` | Public | `CK.DB.Actor.GroupTable.DestroyGroupAsync` | `/.cris` |
| `CK.IO.Actor.IDestroyUserCommand` | Public | `CK.DB.Actor.UserTable.DestroyUserAsync` | `/.cris` |
| `CK.IO.Actor.IGetUserProfileQCommand` | Public | `CK.DB.Actor.UserTable.ReadUserProfileAsync` | `/.cris` |
| `CK.IO.Actor.IRemoveAllMembersFromGroupCommand` | Public | `CK.DB.Actor.GroupTable.RemoveAllMembersAsync` | `/.cris` |
| `CK.IO.Actor.IRemoveMemberFromGroupCommand` | Public | `CK.DB.Actor.GroupTable.RemoveMemberAsync` | `/.cris` |
| `CK.IO.Actor.ISetUserNameCommand` | Public | `CK.DB.Actor.UserTable.UserNameSetAsync` | `/.cris` |
| `CK.IO.AuthCenter.IGetRemoteEncryptionKeyQCommand` | Internal | `CK.AppIdentity.AuthCenter.PartyEncryptionKeyDirectoryHandler.HandleAsync` | `/.cris` |
| `CK.IO.AuthCenter.IGetSystemListQCommand` | Internal | `CK.AppIdentity.AuthCenter.RevokePartyHandler.Handle` | `/.cris` |
| `CK.IO.AuthCenter.IReadmitPartyNameCommand` | Public | `CK.AppIdentity.AuthCenter.RevokePartyHandler.HandleAsync` | `/.cris` |
| `CK.IO.AuthCenter.IRevokePartyCommand` | Public | `CK.AppIdentity.AuthCenter.RevokePartyHandler.HandleAsync` | `/.cris` |
| `CK.IO.AuthCenter.ISystemListCommand` | Internal | `CK.AppIdentity.AuthCenter.SystemListHandler.HandleAsync` | `/.cris` |
| `CK.IO.AuthCenter.IVerifyCallerProofCommand` | Internal | `CK.AppIdentity.AuthCenter.VerifyCallerProofHandler.HandleAsync` | `/.cris` |
| `CK.IO.AuthCenter.IVerifyRoutedProofQCommand` | Internal | `CK.AppIdentity.AuthCenter.VerifyRoutedProofHandler.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.Basic.IBasicLoginCommand` | Public | `CK.Auth.BasicLoginHandler.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IClearImpersonationCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IClearImpersonationOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.ICompleteRemoteLoginOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.IGetLoginSchemesQCommand` | Public | `CK.AppIdentity.AuthCenter.AuthCenterCommandHandlers.Handle` | `/.cris` |
| `CK.IO.Authentication.IImpersonateCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IImpersonateOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.ILogoutSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.ILogoutSessionOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.IOpenSessionOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.IRefreshSessionCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IRefreshSessionOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Authentication.IRemoteLoginCallbackCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IStartLoginCommand` | Public | `CK.Auth.AuthenticationSessionHandlers.HandleAsync` | `/.cris/auth` |
| `CK.IO.Authentication.IStartRemoteLoginOperationCommand` | Internal | `CK.AppIdentity.AuthCenter.AuthCenterOperationHandlers.HandleAsync` | `/.cris` |
| `CK.IO.Globalization.Commands.IGetAllCulturesQCommand` | Public | `CK.DB.Globalization.CultureTable.GetAllCulturesAsync` | `/.cris` |
| `CK.IO.Globalization.Commands.IGetCultureHierarchyQCommand` | Public | `CK.DB.Globalization.CultureTable.GetCultureHierarchyAsync` | `/.cris` |
| `CK.IO.Globalization.Commands.IGetCultureQCommand` | Public | `CK.DB.Globalization.CultureTable.GetCultureAsync` | `/.cris` |
| `CK.IO.User.NamedUser.ISetUserNamesCommand` | Public | `CK.DB.User.NamedUser.NamedUserTable.SetNamesAsync` | `/.cris` |
| `CK.IO.User.PreferredCulture.ISetUserExtendedCultureCommand` | Public | `CK.DB.User.PreferredCulture.Package.SetExtendedCultureAsync` | `/.cris` |
| `CK.IO.User.UserPassword.IAddPasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleAddPasswordAsync` | `/.cris` |
| `CK.IO.User.UserPassword.ICreateOrUpdatePasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleCreateOrUpdatePasswordAsync` | `/.cris` |
| `CK.IO.User.UserPassword.IRemovePasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleRemovePasswordAsync` | `/.cris` |
| `CK.IO.User.UserPassword.ISetPasswordCommand` | Public | `CK.DB.User.UserPassword.Package.HandleSetPasswordCommandAsync` | `/.cris` |

### The events

*(none)*

## The Cris clients

| Client | Frontier | Filter | Commands |
|---|---|---|---|
| `App` | `{ "Types": ["*, CK.IO.Authentication", "*, CK.IO.Authentication.Basic"], "ExcludedTypes": ["CK.IO.Authentication.IRemoteLoginCallbackCommand, CK.IO.Authentication"] }` | `Client:App` | `CK.Cris.AmbientValues.IAmbientValuesCollectCommand`, `CK.IO.Authentication.Basic.IBasicLoginCommand`, `CK.IO.Authentication.IClearImpersonationCommand`, `CK.IO.Authentication.IGetLoginSchemesQCommand`, `CK.IO.Authentication.IImpersonateCommand`, `CK.IO.Authentication.ILogoutSessionCommand`, `CK.IO.Authentication.IRefreshSessionCommand`, `CK.IO.Authentication.IRemoteLoginCallbackCommand`, `CK.IO.Authentication.IStartLoginCommand` |

## The other root keys

The App owns none of them (no configurable type, no structural key): they are the sections that its host reads.

`AllowedHosts`, `CK-Monitoring`
