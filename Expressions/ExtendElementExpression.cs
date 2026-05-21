/* Copyright (C) Olivier Nizet https://github.com/onizet/html2openxml - All Rights Reserved
 * 
 * This source is subject to the Microsoft Permissive License.
 * Please see the License.txt file for more information.
 * All other rights reserved.
 * 
 * THIS CODE AND INFORMATION ARE PROVIDED "AS IS" WITHOUT WARRANTY OF ANY 
 * KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE
 * IMPLIED WARRANTIES OF MERCHANTABILITY AND/OR FITNESS FOR A
 * PARTICULAR PURPOSE.
 */
using System;
using System.Collections.Generic;
using System.Globalization;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace HtmlToOpenXml.Expressions;

class ExtendElementExpression(IHtmlElement node, OpenXmlLeafElement? styleProperty = null) : HtmlElementExpression
{
    private readonly OpenXmlLeafElement? defaultStyleProperty = styleProperty;

    protected readonly RunProperties runProperties = new();
    protected HtmlAttributeCollection? styleAttributes;
    protected IHtmlElement node = node;


    /// <inheritdoc/>
    public override IEnumerable<OpenXmlElement> Interpret(ParsingContext context)
    {
        return Interpret(context.CreateChild(this), node.ChildNodes);
    }

    protected virtual IEnumerable<OpenXmlElement> Interpret(
        ParsingContext context, IEnumerable<INode> childNodes)
    {
        var runs = new List<OpenXmlElement>();
        if ("page-number".Equals(node.NodeName, StringComparison.OrdinalIgnoreCase))
        {
            runs.Add(new SimpleField() { Instruction = @" PAGE   \\* MERGEFORMAT " });
            //var run = new Run();
            //run.Append(new PageNumber());
            //runs.Add(run);
        }
        else if ("total-page-count".Equals(node.NodeName, StringComparison.OrdinalIgnoreCase))
        {
            runs.Add(new SimpleField() { Instruction = @" NUMPAGES   \\* MERGEFORMAT " });
        }
        return runs;
    }

    public override void CascadeStyles(OpenXmlElement element)
    {
        throw new NotImplementedException();
    }
}
