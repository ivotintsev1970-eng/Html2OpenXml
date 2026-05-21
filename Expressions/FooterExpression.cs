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
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using AngleSharp.Html.Dom;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HtmlToOpenXml.IO;

namespace HtmlToOpenXml.Expressions;

sealed class FooterExpression(IHtmlElement node) : BlockElementExpression(node)
{

    /// <inheritdoc/>
    public override IEnumerable<OpenXmlElement> Interpret(ParsingContext context)
    {
        //HeaderFooterValues footerType = HeaderFooterValues.Default;
        //var footerPart = ResolveHeaderFooterPart<FooterReference, FooterPart>(footerType);

        //footerPart.Footer ??= new();
        //footerImageLoader ??= new ImagePrefetcher<FooterPart>(footerPart, webRequester);

        //var paragraphs = await ParseCoreAsync(html, footerPart, footerImageLoader,
        //    new ParallelOptions() { CancellationToken = cancellationToken },
        //    htmlStyles.GetParagraphStyle(htmlStyles.DefaultStyles.FooterStyle))
        //    .ConfigureAwait(false);

        //footerPart.Footer.Append(paragraphs);


        return new List<OpenXmlElement>();
    }

}
