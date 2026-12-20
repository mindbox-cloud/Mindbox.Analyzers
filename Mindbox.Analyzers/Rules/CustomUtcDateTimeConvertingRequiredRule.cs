using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MindboxAnalyzers.Rules;

public class CustomUtcDateTimeConvertingRequiredRule : AnalyzerRule, ITreeAnalyzerRule
{
	public CustomUtcDateTimeConvertingRequiredRule()
		: base(
			ruleId: "Mindbox1010",
			title: "Date and time must not be converted with the server's time zone",
			messageFormat: "ToLocalTime and ToUniversalTime can depend on the server's time zone; " +
				"use UTC or convert with an explicit time zone, such as the project's or the customer's",
			description: "ToLocalTime and ToUniversalTime of DateTime convert with the time zone of the server, " +
				"which differs from the time zone of the project or the customer. " +
				"Keep instants in UTC (DateTimeOffset.UtcDateTime, DateTimeKind.Utc) " +
				"and convert to local time only with an explicit time zone.")
	{
	}

	public void AnalyzeTree(SyntaxTree tree, out ICollection<Diagnostic> foundProblems)
	{
		foundProblems = tree
			.GetRoot()
			.DescendantNodes()
			.OfType<InvocationExpressionSyntax>()
			.Where(x => x.Expression.IsKind(SyntaxKind.SimpleMemberAccessExpression))
			.Where(x => ((MemberAccessExpressionSyntax)x.Expression).Name.Identifier.ToString() is "ToUniversalTime"
						or "ToLocalTime")
			.Select(node => CreateDiagnosticForLocation(Location.Create(tree, node.FullSpan)))
			.ToList();
	}
}