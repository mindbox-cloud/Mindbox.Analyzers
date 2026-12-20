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
			title: "Date and time must be converted with an explicit time zone",
			messageFormat: "ToLocalTime and ToUniversalTime use the server's time zone; " +
				"convert with the time zone of the project or the user",
			description: "ToLocalTime and ToUniversalTime convert with the time zone of the server, " +
				"which differs from the time zone of the project or the user. " +
				"Convert date and time with an explicit time zone instead.")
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