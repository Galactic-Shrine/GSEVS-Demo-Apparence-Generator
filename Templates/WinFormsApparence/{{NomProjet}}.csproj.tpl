<Project Sdk="Microsoft.NET.Sdk">

	<PropertyGroup>
		<OutputType>Exe</OutputType>
		<TargetFramework>net10.0-windows</TargetFramework>
		<UseWindowsForms>true</UseWindowsForms>
		<ImplicitUsings>disable</ImplicitUsings>
		<Nullable>enable</Nullable>
		<RootNamespace>{{NamespaceProjet}}</RootNamespace>
		<AssemblyName>{{NomProjet}}</AssemblyName>
		<Product>{{NomProjet}}</Product>
		<AssemblyTitle>{{NomProjet}}</AssemblyTitle>
		<AssemblyVersion>1.0.0.0</AssemblyVersion>
		<FileVersion>$(AssemblyVersion)</FileVersion>
		<Version>$(AssemblyVersion)</Version>
	</PropertyGroup>

	<ItemGroup>
		<ProjectReference Include="{{CheminReferenceApparence}}" />
		<ProjectReference Include="{{CheminReferenceApparenceWinForms}}" />
		<ProjectReference Include="{{CheminReferenceApparenceGsC}}" />
	</ItemGroup>

	<ItemGroup>
		<Content Include="{{CheminThemesGsP}}">
			<Link>Themes\%(Filename)%(Extension)</Link>
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
		</Content>
		<Content Include="{{CheminThemeSombre}}">
			<Link>Themes\Sombre\%(RecursiveDir)%(Filename)%(Extension)</Link>
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
		</Content>
		<Content Include="{{CheminThemeLumineux}}">
			<Link>Themes\Lumineux\%(RecursiveDir)%(Filename)%(Extension)</Link>
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
		</Content>
		<Content Include="Configuration\Apparence.GsC">
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
		</Content>
	</ItemGroup>

</Project>
