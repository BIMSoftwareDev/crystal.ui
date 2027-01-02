using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace Crystal.UI.Tests;

/// <summary>
/// Round-20 F20-CON-05 / F20-QA-07: FrameworkPropertyMetadataOptions are consumed at
/// registration time and absent from the handed-out metadata on every target framework,
/// so the public API snapshot cannot pin them (see docs/SEMVER.md). This inventory pins
/// them from source text instead: every FrameworkPropertyMetadataOptions member at every
/// registration site, keyed by file, dependency-property name (the Register name, or the
/// declaring field name minus its Property suffix as fallback) and option member, as a
/// sorted multiset. Flipping an option (AffectsRender, BindsTwoWayByDefault, Inherits,
/// Journal, ...) fails here until the inventory is updated deliberately. Comments are
/// stripped (string literals preserved) before scanning, mirroring the other literal
/// inventories.
/// </summary>
public class DpMetadataOptionsInventoryTests
{
    [Fact]
    public void FrameworkPropertyMetadataOptions_match_the_pinned_inventory()
    {
        var srcDir = Path.Combine(RepoPaths.Root, "src", "Crystal.UI");
        var found = new List<string>();
        // Compile-time constants are literals for the construction accounting below
        // (round-21 F21-QA-06 follow-up): a const field used as a metadata default
        // (DefaultUniformCornerRadius and kin, possibly declared in a sibling file)
        // carries no variable spelling.
        var constNames = new HashSet<string>(StringComparer.Ordinal);
        var optionVarNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            var declText = StripComments(File.ReadAllText(file));
            foreach (Match decl in Regex.Matches(declText, @"\bconst\s+[\w<>\[\]]+\s+(\w+)\s*="))
            {
                constNames.Add(decl.Groups[1].Value);
            }

            foreach (Match varDecl in Regex.Matches(declText, @"\bFrameworkPropertyMetadataOptions\s+(\w+)"))
            {
                optionVarNames.Add(varDecl.Groups[1].Value);
            }

            foreach (Match varDecl in Regex.Matches(declText, @"\bvar\s+(\w+)\s*=\s*FrameworkPropertyMetadataOptions\b"))
            {
                optionVarNames.Add(varDecl.Groups[1].Value);
            }
        }

        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            var text = StripComments(File.ReadAllText(file));
            // Construction-site accounting (round-21 F21-QA-06): a metadata construction is
            // accounted when a literal FrameworkPropertyMetadataOptions member sits nearby, or
            // when its argument list carries no variable at all (OverrideMetadata-style
            // constructions such as new FrameworkPropertyMetadata(false) pin no options).
            // Options spelled via a shared variable, an alias using or a cast escape the
            // pinned inventory and fail here instead of silently missing from `found`.
            var optionMatches = Regex.Matches(text, @"FrameworkPropertyMetadataOptions\.(\w+)");
            foreach (Match construction in Regex.Matches(text, @"new\s+FrameworkPropertyMetadata(?:<[^>]+>)?\s*\("))
            {
                var accounted = false;
                foreach (Match option in optionMatches)
                {
                    if (Math.Abs(option.Index - construction.Index) <= 700)
                    {
                        accounted = true;
                        break;
                    }
                }

                if (accounted)
                {
                    continue;
                }

                var open = text.IndexOf('(', construction.Index + construction.Length - 1);
                var depth = 0;
                var close = open;
                for (; close < text.Length; close++)
                {
                    if (text[close] == '(')
                    {
                        depth++;
                    }
                    else if (text[close] == ')' && --depth == 0)
                    {
                        break;
                    }
                }

                var argsText = text.Substring(open + 1, Math.Max(0, close - open - 1));
                var argsBuilder = new StringBuilder();
                var inString = false;
                for (var k = 0; k < argsText.Length; k++)
                {
                    var ch = argsText[k];
                    if (inString)
                    {
                        if (ch == '\\')
                        {
                            k++;
                        }
                        else if (ch == '"')
                        {
                            inString = false;
                        }

                        continue;
                    }

                    if (ch == '"')
                    {
                        inString = true;
                        argsBuilder.Append(' ');
                        continue;
                    }

                    argsBuilder.Append(ch);
                }

                var args = Regex.Replace(argsBuilder.ToString(), @"typeof\s*\([^)]*\)", " ");
                args = Regex.Replace(args, @"[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)+", " ");
                var suspicious = new List<string>();
                foreach (Match ident in Regex.Matches(args, @"(?<![\w.])[A-Za-z_]\w*"))
                {
                    if (optionVarNames.Contains(ident.Value) && !constNames.Contains(ident.Value))
                    {
                        suspicious.Add(ident.Value);
                    }
                }

                Assert.True(suspicious.Count == 0, Path.GetFileName(file) + ": FrameworkPropertyMetadata construction at offset " + construction.Index + " passes FrameworkPropertyMetadataOptions variable(s) [" + string.Join(", ", suspicious) + "] with no literal FrameworkPropertyMetadataOptions member within 700 chars - options spelled via a variable escape the pinned inventory (round-21 F21-QA-06)");
            }

            Assert.True(Regex.Matches(text, @"\(\s*FrameworkPropertyMetadataOptions\s*\)").Count == 0,
                Path.GetFileName(file) + ": FrameworkPropertyMetadataOptions cast found - options must be spelled literally at the registration site (round-21 F21-QA-06)");
            Assert.True(Regex.Matches(text, @"using\s+\w+\s*=\s*[\w.]*FrameworkPropertyMetadataOptions").Count == 0,
                Path.GetFileName(file) + ": FrameworkPropertyMetadataOptions alias using found - options must be spelled literally at the registration site (round-21 F21-QA-06)");
            foreach (Match match in Regex.Matches(text, @"FrameworkPropertyMetadataOptions\.(\w+)"))
            {
                var name = "?";
                var windowStart = Math.Max(0, match.Index - 700);
                var window = text.Substring(windowStart, match.Index - windowStart);
                var regs = Regex.Matches(window, @"Register(?:Attached|ReadOnly)?\s*\(\s*(?:nameof\((\w+)\)|""(\w+)"")");
                if (regs.Count > 0)
                {
                    var last = regs[regs.Count - 1];
                    name = last.Groups[1].Success ? last.Groups[1].Value : last.Groups[2].Value;
                }
                else
                {
                    var fields = Regex.Matches(window, @"(\w+)Property\s*=");
                    if (fields.Count > 0)
                    {
                        name = fields[fields.Count - 1].Groups[1].Value;
                    }
                }

                found.Add(Path.GetFileName(file) + "|" + name + "|" + match.Groups[1].Value);
            }
        }

        found.Sort(StringComparer.Ordinal);
        Assert.DoesNotContain(found, entry => entry.Contains("|?|"));
        Assert.Equal(Expected, found);
    }

    private static readonly string[] Expected =
    [
        "Actionbar.Properties.cs|IsOpen|BindsTwoWayByDefault",
        "Arc.cs|Maximum|AffectsRender",
        "Arc.cs|Minimum|AffectsRender",
        "Arc.cs|StartAngle|AffectsRender",
        "Arc.cs|StrokeLineCap|AffectsRender",
        "Arc.cs|StrokeThickness|AffectsRender",
        "Arc.cs|Stroke|AffectsRender",
        "Arc.cs|Stroke|SubPropertiesDoNotAffectRender",
        "Arc.cs|SweepAngle|AffectsRender",
        "Arc.cs|TrackStroke|AffectsRender",
        "Arc.cs|TrackStroke|SubPropertiesDoNotAffectRender",
        "Arc.cs|Value|AffectsRender",
        "Banner.cs|IsOpen|BindsTwoWayByDefault",
        "Card.cs|ClipContent|AffectsRender",
        "Card.cs|EffectiveCornerRadius|AffectsRender",
        "Card.cs|FooterPadding|AffectsMeasure",
        "Card.cs|HeaderPadding|AffectsMeasure",
        "Card.cs|IsFooterDividerVisible|AffectsMeasure",
        "Card.cs|IsHeaderDividerVisible|AffectsMeasure",
        "Card.cs|UniformCornerRadius|AffectsMeasure",
        "Card.cs|UniformCornerRadius|AffectsRender",
        "ComboBoxAssist.States.cs|SearchText|BindsTwoWayByDefault",
        "ComboBoxAssist.States.cs|ShowCheckMark|Inherits",
        "CrystalTreeView.cs|BindableSelectedItem|BindsTwoWayByDefault",
        "CrystalWindow.Banner.cs|IsBannerOpen|BindsTwoWayByDefault",
        "DataGridAssist.Chrome.cs|EmptyContent|Inherits",
        "DataGridAssist.Chrome.cs|EmptyText|Inherits",
        "DataGridAssist.Chrome.cs|IsLoading|Inherits",
        "DataGridAssist.Chrome.cs|LoadingText|Inherits",
        "DataGridAssist.Properties.cs|CellPadding|Inherits",
        "DataGridAssist.Properties.cs|ColumnHeaderMinHeight|Inherits",
        "DataGridAssist.Properties.cs|ColumnHeaderPadding|Inherits",
        "DataGridAssist.Properties.cs|HeaderBackground|Inherits",
        "DataGridAssist.Properties.cs|HoverBackground|Inherits",
        "DataGridAssist.Properties.cs|SelectedBackground|Inherits",
        "DataGridAssist.Properties.cs|SelectedCellBorderBrush|Inherits",
        "DataGridAssist.Properties.cs|SelectedForeground|Inherits",
        "DataGridAssist.Properties.cs|SelectionIndicatorBrush|Inherits",
        "DataGridAssist.Properties.cs|ShowRowHover|Inherits",
        "DataGridAssist.Properties.cs|ShowSelectionIndicator|Inherits",
        "DataGridAssist.Properties.cs|UniformCornerRadius|AffectsRender",
        "DataGridAssist.cs|PreventHorizontalJumpOnClick|Inherits",
        "DialogHost.Properties.cs|IsOpen|BindsTwoWayByDefault",
        "DividerLine.cs|LineStyle|AffectsRender",
        "DividerLine.cs|LineThickness|AffectsMeasure",
        "DividerLine.cs|LineThickness|AffectsRender",
        "DividerLine.cs|Orientation|AffectsMeasure",
        "DividerLine.cs|Orientation|AffectsRender",
        "DividerLine.cs|Stroke|AffectsRender",
        "DividerPanel.cs|EdgeLineLength|AffectsArrange",
        "DividerPanel.cs|EdgeLineLength|AffectsMeasure",
        "DividerPanel.cs|HasHeader|AffectsArrange",
        "DividerPanel.cs|HasHeader|AffectsMeasure",
        "DividerPanel.cs|HeaderGap|AffectsArrange",
        "DividerPanel.cs|HeaderGap|AffectsMeasure",
        "DividerPanel.cs|HeaderPlacement|AffectsArrange",
        "DividerPanel.cs|HeaderPlacement|AffectsMeasure",
        "DividerPanel.cs|Inset|AffectsArrange",
        "DividerPanel.cs|Inset|AffectsMeasure",
        "DividerPanel.cs|Orientation|AffectsArrange",
        "DividerPanel.cs|Orientation|AffectsMeasure",
        "DrawerHost.Drawer.Bottom.cs|IsBottomDrawerOpen|BindsTwoWayByDefault",
        "DrawerHost.Drawer.Left.cs|IsLeftDrawerOpen|BindsTwoWayByDefault",
        "DrawerHost.Drawer.Right.cs|IsRightDrawerOpen|BindsTwoWayByDefault",
        "DrawerHost.Drawer.Top.cs|IsTopDrawerOpen|BindsTwoWayByDefault",
        "ElevationAssist.cs|Elevation|AffectsRender",
        "ExpanderAssist.Description.cs|DescriptionFontSize|AffectsMeasure",
        "ExpanderAssist.Description.cs|DescriptionForeground|AffectsRender",
        "ExpanderAssist.Description.cs|DescriptionMargin|AffectsMeasure",
        "ExpanderAssist.Header.cs|HasLeadingIcon|AffectsMeasure",
        "ExpanderAssist.Header.cs|IconForeground|AffectsRender",
        "ExpanderAssist.Header.cs|IconMargin|AffectsMeasure",
        "ExpanderAssist.Header.cs|IconSize|AffectsMeasure",
        "ExpanderAssist.HeaderAction.cs|HeaderActionMargin|AffectsMeasure",
        "ExpanderAssist.HeaderDivider.cs|HeaderDividerBrush|AffectsRender",
        "ExpanderAssist.HeaderDivider.cs|HeaderDividerMargin|AffectsMeasure",
        "ExpanderAssist.HeaderDivider.cs|IsHeaderDividerVisible|AffectsMeasure",
        "ExpanderAssist.Indicator.cs|ToggleForeground|AffectsRender",
        "ExpanderAssist.Indicator.cs|ToggleKind|AffectsMeasure",
        "ExpanderAssist.Indicator.cs|TogglePlacement|AffectsMeasure",
        "ExpanderAssist.Indicator.cs|ToggleSize|AffectsMeasure",
        "ExpanderAssist.Properties.cs|CornerRadius|AffectsMeasure",
        "ExpanderAssist.Properties.cs|CornerRadius|AffectsRender",
        "ExpanderAssist.Properties.cs|UniformCornerRadius|AffectsMeasure",
        "ExpanderAssist.Properties.cs|UniformCornerRadius|AffectsRender",
        "ExpanderAssist.Surface.cs|HeaderBackground|AffectsRender",
        "ExpanderAssist.Surface.cs|HeaderFontFamily|AffectsMeasure",
        "ExpanderAssist.Surface.cs|HeaderFontSize|AffectsMeasure",
        "ExpanderAssist.Surface.cs|HeaderFontWeight|AffectsMeasure",
        "ExpanderAssist.Surface.cs|HeaderForeground|AffectsRender",
        "ExpanderAssist.Surface.cs|HeaderHoverBackground|AffectsRender",
        "ExpanderAssist.Surface.cs|HeaderPressedBackground|AffectsRender",
        "ExpanderAssist.Surface.cs|HorizontalHeaderPadding|AffectsMeasure",
        "ExpanderAssist.Surface.cs|RotateVerticalHeader|AffectsMeasure",
        "ExpanderAssist.Surface.cs|StretchHeader|AffectsMeasure",
        "ExpanderAssist.Surface.cs|VerticalHeaderPadding|AffectsMeasure",
        "GroupBoxAssist.Action.cs|HeaderActionMargin|AffectsMeasure",
        "GroupBoxAssist.Action.cs|HeaderDividerBrush|AffectsRender",
        "GroupBoxAssist.Action.cs|HeaderDividerMargin|AffectsMeasure",
        "GroupBoxAssist.Action.cs|IsHeaderDividerVisible|AffectsMeasure",
        "GroupBoxAssist.Description.cs|DescriptionFontSize|AffectsMeasure",
        "GroupBoxAssist.Description.cs|DescriptionForeground|AffectsRender",
        "GroupBoxAssist.Description.cs|DescriptionMargin|AffectsMeasure",
        "GroupBoxAssist.Header.cs|HeaderBackground|AffectsRender",
        "GroupBoxAssist.Header.cs|HeaderFontFamily|AffectsMeasure",
        "GroupBoxAssist.Header.cs|HeaderFontSize|AffectsMeasure",
        "GroupBoxAssist.Header.cs|HeaderFontWeight|AffectsMeasure",
        "GroupBoxAssist.Header.cs|HeaderForeground|AffectsRender",
        "GroupBoxAssist.Header.cs|HeaderPadding|AffectsMeasure",
        "GroupBoxAssist.Header.cs|HorizontalHeaderAlignment|AffectsArrange",
        "GroupBoxAssist.Icon.cs|IconForeground|AffectsRender",
        "GroupBoxAssist.Icon.cs|IconMargin|AffectsMeasure",
        "GroupBoxAssist.Icon.cs|IconSize|AffectsMeasure",
        "GroupBoxAssist.Properties.cs|CornerRadius|AffectsMeasure",
        "GroupBoxAssist.Properties.cs|CornerRadius|AffectsRender",
        "GroupBoxAssist.Properties.cs|UniformCornerRadius|AffectsMeasure",
        "GroupBoxAssist.Properties.cs|UniformCornerRadius|AffectsRender",
        "ListViewAssist.cs|CornerRadius|AffectsRender",
        "ListViewAssist.cs|HeaderRowBackground|Inherits",
        "ListViewAssist.cs|ListViewItemMargin|Inherits",
        "ListViewAssist.cs|ListViewItemPadding|Inherits",
        "ListViewAssist.cs|SelectionIndicatorBrush|Inherits",
        "ListViewAssist.cs|ShowHover|Inherits",
        "ListViewAssist.cs|ShowSelected|Inherits",
        "ListViewAssist.cs|ShowSelectionIndicator|Inherits",
        "ListViewAssist.cs|UniformCornerRadius|AffectsRender",
        "ListViewItemAssist.cs|CornerRadius|Inherits",
        "ListViewItemAssist.cs|HoverBackground|Inherits",
        "ListViewItemAssist.cs|SelectedBackground|Inherits",
        "ListViewItemAssist.cs|SelectedFontWeight|Inherits",
        "ListViewItemAssist.cs|SelectedForeground|Inherits",
        "ListViewItemAssist.cs|SelectionIndicatorCornerRadius|Inherits",
        "ListViewItemAssist.cs|SelectionIndicatorHeight|Inherits",
        "ListViewItemAssist.cs|SelectionIndicatorMargin|Inherits",
        "ListViewItemAssist.cs|SelectionIndicatorWidth|Inherits",
        "MenuAssist.cs|IconSize|Inherits",
        "MenuAssist.cs|MaxDropDownHeight|Inherits",
        "MenuAssist.cs|UseKbdShortcut|Inherits",
        "PackIcon.Properties.cs|DefaultSize|AffectsMeasure",
        "PackIcon.Properties.cs|DefaultSize|Inherits",
        "PackIcon.Properties.cs|Size|AffectsMeasure",
        "PasswordBoxAssist.Properties.cs|BindablePassword|BindsTwoWayByDefault",
        "PasswordBoxAssist.Properties.cs|IsPasswordRevealed|BindsTwoWayByDefault",
        "PopupBox.Properties.cs|IsPopupOpen|BindsTwoWayByDefault",
        "ShadowAssist.cs|CacheMode|Inherits",
        "ShadowAssist.cs|Darken|AffectsRender",
        "ShadowAssist.cs|ShadowAnimationDuration|Inherits",
        "TabPrimitives.cs|IsFullWidth|AffectsArrange",
        "TabPrimitives.cs|IsFullWidth|AffectsMeasure",
        "TabPrimitives.cs|ItemSpacing|AffectsArrange",
        "TabPrimitives.cs|ItemSpacing|AffectsMeasure",
        "TabPrimitives.cs|Placement|AffectsArrange",
        "TabPrimitives.cs|Placement|AffectsMeasure",
        "Tag.Interactive.cs|IsSelected|BindsTwoWayByDefault",
        "TransitionAssist.cs|DisableTransitions|Inherits",
        "TreeItemsCollapseDecorator.cs|Progress|AffectsMeasure",
        "TreeViewAssist.cs|SelectedItem|BindsTwoWayByDefault",
        "TreeViewItemAssist.CheckBox.cs|IsChecked|BindsTwoWayByDefault",
        "TreeViewPrimitives.cs|ExpanderColumnWidth|AffectsRender",
        "TreeViewPrimitives.cs|IndentGuideBrush|AffectsRender",
        "TreeViewPrimitives.cs|IndentGuideThickness|AffectsRender",
        "TreeViewPrimitives.cs|IndentSize|AffectsMeasure",
        "TreeViewPrimitives.cs|IndentSize|AffectsRender",
        "TreeViewPrimitives.cs|ShowIndentGuides|AffectsRender",
        "ValidationAssist.cs|OnlyShowOnFocus|Inherits",
        "ValidationAssist.cs|PopupPlacement|Inherits",
        "ValidationAssist.cs|Suppress|Inherits",
        "ValidationAssist.cs|UsePopup|Inherits"
    ];

    // Comment stripper preserving string literals (their text can carry DP names):
    // mirrors the state machine of the round-20 prototype inventory exactly.
    private static string StripComments(string text)
    {
        var result = new StringBuilder(text.Length);
        var state = 0; // 0 code, 1 line comment, 2 block comment, 3 string, 4 verbatim string, 5 char
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            var next = i + 1 < text.Length ? text[i + 1] : '\0';
            switch (state)
            {
                case 0:
                    if (c == '/' && next == '/') { state = 1; result.Append("  "); i++; }
                    else if (c == '/' && next == '*') { state = 2; result.Append("  "); i++; }
                    else if (c == '@' && next == '"') { state = 4; result.Append(c); }
                    else if (c == '"') { state = 3; result.Append(c); }
                    else if (c == '\'') { state = 5; result.Append(c); }
                    else result.Append(c);
                    break;
                case 1:
                    if (c == '\n') { state = 0; result.Append(c); }
                    else result.Append(' ');
                    break;
                case 2:
                    if (c == '*' && next == '/') { state = 0; result.Append("  "); i++; }
                    else result.Append(c == '\n' ? '\n' : ' ');
                    break;
                case 3:
                    result.Append(c);
                    if (c == '\\' && i + 1 < text.Length) result.Append(text[++i]);
                    else if (c == '"') state = 0;
                    break;
                case 4:
                    result.Append(c);
                    if (c == '"')
                    {
                        if (next == '"') { result.Append(next); i++; }
                        else state = 0;
                    }
                    break;
                case 5:
                    result.Append(c);
                    if (c == '\\' && i + 1 < text.Length) result.Append(text[++i]);
                    else if (c == '\'') state = 0;
                    break;
            }
        }

        return result.ToString();
    }

    // Round-28 F28-CMP-04: fail-closed coerce-slot classification for the metadata
    // call inside one registration block. Unambiguous coerce slots (the 3-arg
    // PropertyMetadata coerce slot; the FrameworkPropertyMetadata slot after the
    // changed callback, with or without options) must hold a named Coerce*
    // method group or an explicit null: a lambda or any other expression there is
    // uncaptured. The ambiguous 2-arg slot (changed callback or coerce) only
    // fails when the lambda cannot be a changed callback, i.e. it never touches
    // the DependencyPropertyChangedEventArgs members (NewValue/OldValue/
    // PropertyName) the checked-in changed lambdas use.
    // Round-29 F29-CMP-03: the bare identifiers currently passed in the ambiguous
    // 2-arg slot (changed-callback method groups; CoerceToolTipIsEnabled is the one
    // pinned coerce that legitimately sits there via OverrideMetadata). Any other bare
    // identifier in that slot — renamed coerce helpers included — fails the inventory
    // until pinned here deliberately.
    private static readonly HashSet<string> AllowedAmbiguousCallbackNames = new(StringComparer.Ordinal)
    {
        "CoerceToolTipIsEnabled", "ItemsChangedHandler", "ListSortDirectionPropertyChangedCallback",
        "OnActionContentChanged", "OnAdditionalMessageChanged", "OnApplyColumnStylesChanged",
        "OnAssistPropertyChanged", "OnAutoHideInWindowChanged", "OnAutoToolTipChanged",
        "OnCancelButtonContentChanged", "OnCloseButtonCommandChanged", "OnCloseButtonCommandParameterChanged",
        "OnCloseOnEscapeChanged", "OnColumnElementStyleChanged", "OnCommandChanged",
        "OnCommandParameterChanged", "OnCornerGeometryFactorChanged", "OnCornerGeometryInvalidated",
        "OnCornerPropertyChanged", "OnCounterChanged", "OnDescriptionChanged",
        "OnDrawerSpecificOpenModeChanged", "OnEnableEditBoxAssistChanged", "OnEnablePillClipChanged",
        "OnErrorTextChanged", "OnExpandedLeadingIconChanged", "OnFooterChanged",
        "OnFormattingPropertyChanged", "OnGroupNameChanged", "OnHasIconChanged",
        "OnHeaderActionChanged", "OnHeaderChanged", "OnHeaderHeightChanged",
        "OnHelperTextChanged", "OnHideOnFocusChanged", "OnHintChanged",
        "OnHintProxyChanged", "OnIconChanged", "OnIconForegroundChanged",
        "OnIconKindChanged", "OnInteractivityFactorChanged", "OnIsActivePropertyChanged",
        "OnIsAnimationEnabledChanged", "OnIsContentCachedChanged", "OnIsEmptyStateVisibleChanged",
        "OnIsExpandedChanged", "OnIsManagedChanged", "OnIsMonitoringChanged",
        "OnIsSearchEnabledChanged", "OnIsSmoothAnimationEnabledChanged", "OnIsWindowResizeSuppressedInternalChanged",
        "OnKindChanged", "OnLayoutContentAffectingChanged", "OnLeadingIconChanged",
        "OnLeftContentChanged", "OnMessageQueueChanged", "OnOpenModeChanged",
        "OnOptionalBrushChanged", "OnPercentageSourceChanged", "OnPlacementPropertyChanged",
        "OnPopupBoxContentChanged", "OnPopupModeChanged", "OnPositionPropertyChanged",
        "OnPropertyChanged", "OnRightContentChanged", "OnScrollModeChanged",
        "OnScrollingBehaviourChanged", "OnSearchConfigurationChanged", "OnShowNotFoundTextChanged",
        "OnShowSeparatorsChanged", "OnSizeChanged", "OnSpinChanged",
        "OnSpinParameterChanged", "OnStatusPropertiesChanged", "OnSupportHorizontalScrollChanged",
        "OnSyncHeaderScrollChanged", "OnSyncHorizontalOffsetChanged", "OnSyncVerticalOffsetChanged",
        "OnTargetChanged", "OnTextFieldCornerRadiusChanged", "OnTitleChanged",
        "OnToggleAutomationNameChanged", "OnToggleContentChanged", "OnTrailingIconChanged",
        "OnTransformParameterChanged", "OnUniformCornerRadiusChanged", "OnUseSmartPopupPlacementChanged",
        "OnValueChanged", "OnWheelChainingChanged", "SelectedItemChangedHandler",
        "UpdateLogicalChilds", "_presetChangedCallback", "_visualSyncCallback",
    };

    private static void CollectUncapturedCoerce(string block, string fileName, string? propertyName, int at, List<string> uncaptured)
    {
        var match = Regex.Match(block, @"(FrameworkPropertyMetadata|PropertyMetadata)\s*\(");
        if (!match.Success)
        {
            return;
        }

        var open = block.IndexOf('(', match.Index);
        var depth = 0;
        var end = -1;
        for (var i = open; i < block.Length; i++)
        {
            if (block[i] == '(')
            {
                depth++;
            }
            else if (block[i] == ')' && --depth == 0)
            {
                end = i;
                break;
            }
        }

        if (end < 0)
        {
            return;
        }

        var call = block.Substring(match.Index, end - match.Index + 1);
        var arguments = SplitTopLevelArguments(call)
            .Select(argument => argument.Trim().TrimEnd(')').Trim())
            .ToArray();
        var isFramework = match.Groups[1].Value.StartsWith("Framework", StringComparison.Ordinal);
        int? coerceIndex = null;
        int? ambiguousIndex = null;
        if (!isFramework)
        {
            if (arguments.Length == 2)
            {
                ambiguousIndex = 1;
            }
            else if (arguments.Length >= 3)
            {
                coerceIndex = 2;
            }
        }
        else if (arguments.Length >= 2 && arguments[1].Contains("FrameworkPropertyMetadataOptions"))
        {
            if (arguments.Length >= 4)
            {
                coerceIndex = 3;
            }
        }
        else if (arguments.Length == 2)
        {
            ambiguousIndex = 1;
        }
        else if (arguments.Length == 3)
        {
            coerceIndex = 2;
        }
        else if (arguments.Length >= 4)
        {
            coerceIndex = 2;
        }

        var label = fileName + ":" + (propertyName ?? "?") + " @" + at;
        if (coerceIndex is not null && coerceIndex.Value < arguments.Length)
        {
            var argument = arguments[coerceIndex.Value];
            if (argument != "null" && !Regex.IsMatch(argument, @"^(?:[A-Za-z0-9_]+\.)?Coerce[A-Za-z0-9]+$"))
            {
                uncaptured.Add(label + " coerce=<" + argument + ">");
            }
        }
        else if (ambiguousIndex is not null && ambiguousIndex.Value < arguments.Length)
        {
            var argument = arguments[ambiguousIndex.Value];
            if (argument.Contains("=>")
                && !argument.Contains(".NewValue")
                && !argument.Contains(".OldValue")
                && !argument.Contains(".PropertyName"))
            {
                uncaptured.Add(label + " ambiguous-lambda=<" + argument + ">");
            }
            else
            {
                // Round-29 F29-CMP-03: a bare identifier in the ambiguous slot that is
                // not a pinned changed callback (a renamed coerce helper included)
                // fails closed instead of passing silently.
                var bare = Regex.Match(argument, @"^(?:[A-Za-z0-9_]+\.)?([A-Za-z0-9_]+)$");
                if (bare.Success && argument != "null" && !AllowedAmbiguousCallbackNames.Contains(bare.Groups[1].Value))
                {
                    uncaptured.Add(label + " ambiguous-callback=<" + argument + ">");
                }
            }
        }
    }

    // Splits a Register call block on its top-level commas (round-25 F25-CMP-04), so
    // the validator slot can be told apart from lambdas nested inside the metadata.
    private static List<string> SplitTopLevelArguments(string block)
    {
        var arguments = new List<string>();
        var current = new StringBuilder();
        var parenDepth = 0;
        var braceDepth = 0;
        var bracketDepth = 0;
        var seenParen = false;
        foreach (var c in block)
        {
            if (!seenParen)
            {
                if (c == '(')
                {
                    seenParen = true;
                }

                continue;
            }

            if (c == '(') parenDepth++;
            else if (c == ')') parenDepth--;
            else if (c == '{') braceDepth++;
            else if (c == '}') braceDepth--;
            else if (c == '[') bracketDepth++;
            else if (c == ']') bracketDepth--;
            else if (c == ',' && parenDepth == 0 && braceDepth == 0 && bracketDepth == 0)
            {
                arguments.Add(current.ToString());
                current.Clear();
                continue;
            }

            current.Append(c);
        }

        if (current.Length > 0)
        {
            arguments.Add(current.ToString());
        }

        return arguments;
    }
    [Fact]
    public void ValidateValueCallback_sites_match_the_pinned_inventory()
    {
        // Round-21 F21-CON-05 pinned the zero; round-24 F24-CMP-04 makes the inventory
        // match reality instead: validate callbacks are registered as IsValid* method
        // groups (never the literal ValidateValueCallback token) and the snapshot prints
        // no validate segment, so this pinned site list is the only guard that keeps a
        // removed or retargeted validator from shipping invisibly. The snapshot segment
        // route was deliberately not taken: a validate= segment would reclassify every
        // site as a snapshot addition and force a harvest (and a MINOR train) per validator.
        // The scan walks each Register/RegisterAttached/RegisterReadOnly call to its
        // balanced closing paren (lambdas inside metadata must not truncate the block);
        // registrations named by a constant fall back to the enclosing DP field name.
        // Round-25 F25-CMP-04: the scan also cross-counts every IsValid token inside a
        // Register block (an orphan token fails) and rejects a lambda or any other
        // non-IsValid expression in the fifth (validator) argument slot, so swapping
        // a method-group validator for a lambda cannot slip past the inventory.
        var srcDir = Path.Combine(RepoPaths.Root, "src", "Crystal.UI");
        var found = new List<string>();
        var literalFound = new List<string>();
        var orphanValidators = new List<string>();
        var lambdaValidators = new List<string>();
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            var text = StripComments(File.ReadAllText(file));
            foreach (Match match in Regex.Matches(text, @"ValidateValueCallback"))
            {
                literalFound.Add(Path.GetFileName(file) + ": " + match.Index);
            }

            foreach (Match match in Regex.Matches(text, @"Register(?:Attached|ReadOnly)?\s*\("))
            {
                var depth = 0;
                var end = -1;
                for (var i = match.Index; i < text.Length; i++)
                {
                    if (text[i] == '(')
                    {
                        depth++;
                    }
                    else if (text[i] == ')' && --depth == 0)
                    {
                        end = i;
                        break;
                    }
                }

                if (end < 0)
                {
                    continue;
                }

                var block = text.Substring(match.Index, end - match.Index).TrimEnd();
                var nameMatch = Regex.Match(block, @"\(\s*""([^""]+)""");
                string? propertyName = nameMatch.Success ? nameMatch.Groups[1].Value : null;
                if (propertyName is null)
                {
                    var windowStart = Math.Max(0, match.Index - 400);
                    var fieldMatches = Regex.Matches(text.Substring(windowStart, match.Index - windowStart), @"DependencyProperty\s+([A-Za-z0-9_]+)\s*=");
                    if (fieldMatches.Count > 0)
                    {
                        var field = fieldMatches[fieldMatches.Count - 1].Groups[1].Value;
                        propertyName = field.EndsWith("Property", StringComparison.Ordinal)
                            ? field.Substring(0, field.Length - "Property".Length)
                            : field;
                    }
                }

                var validator = Regex.Match(block, @",\s*(?:[A-Za-z0-9_]+\.)?(IsValid[A-Za-z0-9]+)$");
                if (propertyName is not null && validator.Success)
                {
                    found.Add(Path.GetFileName(file) + ":" + propertyName + "=" + validator.Groups[1].Value);
                }

                foreach (Match token in Regex.Matches(block, @"IsValid[A-Z][A-Za-z0-9]*"))
                {
                    if (propertyName is null || !validator.Success || validator.Groups[1].Value != token.Value)
                    {
                        orphanValidators.Add(Path.GetFileName(file) + ":" + token.Value + " @" + match.Index);
                    }
                }

                var arguments = SplitTopLevelArguments(block);
                if (arguments.Count >= 5)
                {
                    var last = arguments[arguments.Count - 1];
                    if (last.Contains("=>"))
                    {
                        lambdaValidators.Add(Path.GetFileName(file) + " @" + match.Index);
                    }
                    else if (!Regex.IsMatch(last, @"IsValid[A-Z][A-Za-z0-9]*"))
                    {
                        orphanValidators.Add(Path.GetFileName(file) + ":last-arg=" + last.Trim() + " @" + match.Index);
                    }
                }
            }
        }

        found.Sort(StringComparer.Ordinal);
        var expected = new[]
        {
            "Actionbar.Properties.cs:SelectionCount=IsValidSelectionCount",
            "Actionbar.Properties.cs:UniformCornerRadius=IsValidCornerRadius",
            "Badge.Properties.cs:MaxValue=IsValidMaxValue",
            "BadgeAssist.cs:MaxValue=IsValidMaxValue",
            "Badged.cs:MaxValue=IsValidMaxValue",
            "Banner.cs:IconSize=IsValidLengthOrAuto",
            "ButtonAssist.cs:LeadingIconSize=IsValidLengthOrAuto",
            "ButtonAssist.cs:TrailingIconSize=IsValidLengthOrAuto",
            "ButtonAssist.cs:UniformCornerRadius=IsValidUniformCornerRadius",
            "Card.cs:UniformCornerRadius=IsValidCornerRadius",
            "CheckBoxAssist.Properties.cs:IndicatorHeight=IsValidLengthOrAuto",
            "CheckBoxAssist.Properties.cs:IndicatorWidth=IsValidLengthOrAuto",
            "CheckBoxAssist.Properties.cs:ThumbSize=IsValidNonNegativeDouble",
            "ComboBoxAssist.Addons.cs:ChevronIconSize=IsValidLengthOrAuto",
            "ComboBoxAssist.Addons.cs:IconSize=IsValidLengthOrAuto",
            "ComboBoxAssist.Addons.cs:LeadingIconSize=IsValidLengthOrAuto",
            "ComboBoxAssist.Chrome.cs:FieldMinHeight=IsValidNonNegativeDouble",
            "ComboBoxAssist.States.cs:DropDownVerticalOffset=IsValidFiniteDouble",
            "ComboBoxAssist.States.cs:MaxDropDownWidth=IsValidLengthOrUnbounded",
            "CrystalDialogBase.Properties.cs:UniformCornerRadius=IsValidNonNegativeDouble",
            "CrystalWindow.Properties.cs:BottomMargin=IsValidLengthOrAuto",
            "CrystalWindow.Properties.cs:HeaderHeight=IsValidNonNegativeDouble",
            "CrystalWindow.Properties.cs:LeftMargin=IsValidLengthOrAuto",
            "CrystalWindow.Properties.cs:RightMargin=IsValidLengthOrAuto",
            "CrystalWindow.Properties.cs:UniformCornerRadius=IsValidNonNegativeDouble",
            "DataGridAssist.Properties.cs:ColumnHeaderMinHeight=IsValidNonNegativeDouble",
            "DataGridAssist.Properties.cs:UniformCornerRadius=IsValidNonNegativeDouble",
            "DialogHost.Properties.cs:DialogContentUniformCornerRadius=IsValidNonNegativeDouble",
            "DialogHost.Properties.cs:OverlayOpacity=IsValidOpacity",
            "DialogHostControlBase.Properties.cs:UniformCornerRadius=IsValidNonNegativeDouble",
            "Divider.Properties.cs:EdgeLineLength=IsValidNonNegativeDouble",
            "Divider.Properties.cs:HeaderGap=IsValidNonNegativeDouble",
            "Divider.Properties.cs:IconSize=IsValidNonNegativeDouble",
            "Divider.Properties.cs:Inset=IsValidThickness",
            "Divider.Properties.cs:LineThickness=IsValidNonNegativeDouble",
            "DividerPanel.cs:EdgeLineLength=IsValidNonNegativeDouble",
            "DividerPanel.cs:HeaderGap=IsValidNonNegativeDouble",
            "DividerPanel.cs:Inset=IsValidThickness",
            "DrawerHost.Properties.cs:CloseDuration=IsValidDuration",
            "DrawerHost.Properties.cs:OpenDuration=IsValidDuration",
            "ExpanderAssist.Description.cs:DescriptionFontSize=IsValidFontSize",
            "ExpanderAssist.Header.cs:IconSize=IsValidLengthOrAuto",
            "ExpanderAssist.Indicator.cs:ToggleSize=IsValidLengthOrAuto",
            "ExpanderAssist.Properties.cs:CornerRadius=IsValidCornerRadiusStruct",
            "ExpanderAssist.Properties.cs:UniformCornerRadius=IsValidUniformCornerRadiusOrNaN",
            "ExpanderAssist.Surface.cs:HeaderFontSize=IsValidFontSize",
            "GroupBoxAssist.Description.cs:DescriptionFontSize=IsValidFontSize",
            "GroupBoxAssist.Header.cs:HeaderFontSize=IsValidFontSize",
            "GroupBoxAssist.Icon.cs:IconSize=IsValidLengthOrAuto",
            "GroupBoxAssist.Properties.cs:CornerRadius=IsValidCornerRadiusStruct",
            "GroupBoxAssist.Properties.cs:UniformCornerRadius=IsValidUniformCornerRadius",
            "ListViewAssist.cs:UniformCornerRadius=IsValidNonNegativeDouble",
            "ListViewItemAssist.cs:SelectionIndicatorHeight=IsValidLengthOrAuto",
            "ListViewItemAssist.cs:SelectionIndicatorWidth=IsValidNonNegativeDouble",
            "MenuAssist.cs:IconSize=IsValidIconSize",
            "MenuAssist.cs:MaxDropDownHeight=IsValidNonNegativeDouble",
            "PackIcon.Properties.cs:DefaultSize=IsValidDefaultSize",
            "PackIcon.Properties.cs:Rotation=IsValidFiniteDouble",
            "PackIcon.Properties.cs:Size=IsValidSizeOrNaN",
            "PackIcon.Spin.cs:SpinDuration=IsValidFiniteDouble",
            "PackIconContainer.Properties.cs:IconSize=IsValidNonNegativeDouble",
            "PackIconContainer.Properties.cs:SpinDuration=IsValidFiniteDouble",
            "PopupBox.Properties.cs:PopupHorizontalOffset=IsValidFiniteDouble",
            "PopupBox.Properties.cs:PopupUniformCornerRadius=IsValidCornerRadius",
            "PopupBox.Properties.cs:PopupVerticalOffset=IsValidFiniteDouble",
            "PopupBox.Properties.cs:SideOffset=IsValidFiniteDouble",
            "ProgressBarAssist.cs:SmoothAnimationDuration=IsValidDuration",
            "RadioButtonAssist.Indicator.cs:DotSize=IsValidLengthOrAuto",
            "RadioButtonAssist.Indicator.cs:IndicatorSize=IsValidLengthOrAuto",
            "ScrollBarAssist.cs:ThumbHoverThickness=IsValidNonNegativeDouble",
            "ScrollBarAssist.cs:ThumbMinLength=IsValidNonNegativeDouble",
            "ScrollBarAssist.cs:ThumbThickness=IsValidNonNegativeDouble",
            "ShadowAssist.cs:ShadowAnimationDuration=IsValidDuration",
            "Snackbar.Animation.cs:ActivateDuration=IsValidDuration",
            "Snackbar.Animation.cs:DeactivateDuration=IsValidDuration",
            "Snackbar.Appearance.cs:MaxToastWidth=IsValidNonNegativeDouble",
            "Snackbar.Appearance.cs:MinToastWidth=IsValidNonNegativeDouble",
            "Snackbar.Appearance.cs:SlideOffset=IsValidFiniteOrNaN",
            "Snackbar.Properties.cs:MessageQueue=IsValidMessageQueueValue",
            "SnackbarMessage.cs:ContentMaxHeight=IsValidContentMaxHeight",
            "TabAssist.Properties.cs:ItemSpacing=IsValidNonNegativeDouble",
            "TabAssist.Properties.cs:SelectionIndicatorHeight=IsValidLengthOrAuto",
            "TabAssist.Properties.cs:SelectionIndicatorWidth=IsValidNonNegativeDouble",
            "TabItemAssist.Icons.cs:IconSize=IsValidLengthOrAuto",
            "TabItemAssist.Indicator.cs:SelectionIndicatorHeight=IsValidLengthOrAuto",
            "TabItemAssist.Indicator.cs:SelectionIndicatorWidth=IsValidNonNegativeDouble",
            "TabPrimitives.cs:ItemSpacing=IsValidNonNegativeDouble",
            "TabStripScrollViewer.cs:ScrollStep=IsValidPositiveDouble",
            "Tag.Properties.cs:IconSize=IsValidLengthOrAuto",
            "TextBoxAssist.Chrome.cs:LeadingIconSize=IsValidLengthOrAuto",
            "TextBoxAssist.Chrome.cs:TrailingIconSize=IsValidLengthOrAuto",
            "TextBoxAssist.Properties.cs:FieldMinHeight=IsValidNonNegativeDouble",
            "TreeViewAssist.Properties.cs:IndentGuideThickness=IsValidNonNegativeDouble",
            "TreeViewAssist.Properties.cs:IndentSize=IsValidNonNegativeDouble",
            "TreeViewItemAssist.Icons.cs:IconSize=IsValidLengthOrAuto",
            "TreeViewPrimitives.cs:ExpanderColumnWidth=IsValidNonNegativeDouble",
            "TreeViewPrimitives.cs:IndentGuideThickness=IsValidNonNegativeDouble",
            "TreeViewPrimitives.cs:IndentSize=IsValidNonNegativeDouble",
                };
        Assert.Equal(expected, found);
        Assert.Empty(literalFound);
        Assert.True(orphanValidators.Count == 0,
            "Register-block IsValid tokens the inventory did not capture: " + string.Join(", ", orphanValidators));
        Assert.True(lambdaValidators.Count == 0,
            "Register calls with a lambda in the validator (fifth) argument: " + string.Join(", ", lambdaValidators));
    }

    [Fact]
    public void CoerceValueCallback_sites_match_the_pinned_inventory()
    {
        // Round-27 F27-CMP-04: coerce callbacks carry policy (the Snackbar min/max toast
        // width reconciliation, the localized dialog button labels, the DataGrid empty
        // text) but sat outside the validate inventory above, so deleting or retargeting
        // one passed every metadata pin silently. This sibling scan pins every Coerce*
        // method group passed as the coerce argument of a registration (Register blocks
        // plus the PopupBox ToolTipService IsEnabled override), keyed like the validate
        // list, and rejects any Coerce token the capture did not account for.
        // Round-28 F28-CMP-04: the coerce argument slot itself is classified
        // fail-closed (CollectUncapturedCoerce below), so a lambda or any other
        // non-method-group expression in a coerce slot - Register or
        // OverrideMetadata - fails here instead of passing silently, and the
        // OverrideMetadata orphan scan runs before its miss bail-out.
        var srcDir = Path.Combine(RepoPaths.Root, "src", "Crystal.UI");
        var found = new List<string>();
        var orphanCoerce = new List<string>();
        var uncapturedCoerce = new List<string>();
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            var text = StripComments(File.ReadAllText(file));
            foreach (Match match in Regex.Matches(text, @"Register(?:Attached|ReadOnly)?\s*\("))
            {
                var depth = 0;
                var end = -1;
                for (var i = match.Index; i < text.Length; i++)
                {
                    if (text[i] == '(')
                    {
                        depth++;
                    }
                    else if (text[i] == ')' && --depth == 0)
                    {
                        end = i;
                        break;
                    }
                }

                if (end < 0)
                {
                    continue;
                }

                var block = text.Substring(match.Index, end - match.Index).TrimEnd();
                var nameMatch = Regex.Match(block, @"\(\s*""([^""]+)""");
                string? propertyName = nameMatch.Success ? nameMatch.Groups[1].Value : null;
                if (propertyName is null)
                {
                    var windowStart = Math.Max(0, match.Index - 400);
                    var fieldMatches = Regex.Matches(text.Substring(windowStart, match.Index - windowStart), @"DependencyProperty\s+([A-Za-z0-9_]+)\s*=");
                    if (fieldMatches.Count > 0)
                    {
                        var field = fieldMatches[fieldMatches.Count - 1].Groups[1].Value;
                        propertyName = field.EndsWith("Property", StringComparison.Ordinal)
                            ? field.Substring(0, field.Length - "Property".Length)
                            : field;
                    }
                }

                var coerce = Regex.Match(block, @",\s*(?:[A-Za-z0-9_]+\.)?(Coerce[A-Za-z0-9]+)\s*\)");
                if (propertyName is not null && coerce.Success)
                {
                    found.Add(Path.GetFileName(file) + ":" + propertyName + "=" + coerce.Groups[1].Value);
                }

                foreach (Match token in Regex.Matches(block, @"Coerce[A-Z][A-Za-z0-9]*"))
                {
                    if (propertyName is null || !coerce.Success || coerce.Groups[1].Value != token.Value)
                    {
                        orphanCoerce.Add(Path.GetFileName(file) + ":" + token.Value + " @" + match.Index);
                    }
                }

                CollectUncapturedCoerce(block, Path.GetFileName(file), propertyName, match.Index, uncapturedCoerce);
            }

            foreach (Match match in Regex.Matches(text, @"([A-Za-z0-9_.]+)\.OverrideMetadata\s*\("))
            {
                var open = text.IndexOf('(', match.Index + match.Length - 1);
                var depth = 0;
                var end = -1;
                for (var i = open; i < text.Length; i++)
                {
                    if (text[i] == '(')
                    {
                        depth++;
                    }
                    else if (text[i] == ')' && --depth == 0)
                    {
                        end = i;
                        break;
                    }
                }

                if (end < 0)
                {
                    continue;
                }

                var block = text.Substring(open, end - open + 1);
                var coerce = Regex.Match(block, @",\s*(?:[A-Za-z0-9_]+\.)?(Coerce[A-Za-z0-9]+)\s*\)");
                var owner = match.Groups[1].Value;
                var lastSegment = owner.Substring(owner.LastIndexOf('.') + 1);
                var propertyName = lastSegment.EndsWith("Property", StringComparison.Ordinal)
                    ? lastSegment.Substring(0, lastSegment.Length - "Property".Length)
                    : lastSegment;
                // Round-28 F28-CMP-04: orphan scan and coerce-slot classification
                // run before the miss bail-out, so a non-matching OverrideMetadata
                // coerce (delegate creation, a coerce that is not the last metadata
                // argument, a lambda) fails closed instead of passing silently.
                foreach (Match token in Regex.Matches(block, @"Coerce[A-Z][A-Za-z0-9]*"))
                {
                    if (!coerce.Success || coerce.Groups[1].Value != token.Value)
                    {
                        orphanCoerce.Add(Path.GetFileName(file) + ":" + token.Value + " @" + match.Index);
                    }
                }

                CollectUncapturedCoerce(block, Path.GetFileName(file), propertyName, match.Index, uncapturedCoerce);
                if (!coerce.Success)
                {
                    continue;
                }

                found.Add(Path.GetFileName(file) + ":" + propertyName + "=" + coerce.Groups[1].Value);
            }
        }

        // Round-29 F29-CMP-03: every PropertyMetadata/FrameworkPropertyMetadata
        // construction in src/Crystal.UI must sit inside a scanned registration
        // block (Register*, OverrideMetadata or AddOwner), so metadata hoisted to
        // a local variable cannot escape both the capture regex and the orphan scan.
        var outsideBlocks = new List<string>();
        foreach (var file in Directory.EnumerateFiles(srcDir, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            var containmentText = StripComments(File.ReadAllText(file));
            var spans = new List<(int Start, int End)>();
            foreach (Match match in Regex.Matches(containmentText, @"(?:Register(?:AttachedReadOnly|Attached|ReadOnly)?|OverrideMetadata|AddOwner)\s*\("))
            {
                var open = containmentText.IndexOf('(', match.Index + match.Length - 1);
                var depth = 0;
                var end = -1;
                for (var i = open; i < containmentText.Length; i++)
                {
                    if (containmentText[i] == '(')
                    {
                        depth++;
                    }
                    else if (containmentText[i] == ')' && --depth == 0)
                    {
                        end = i;
                        break;
                    }
                }

                if (end >= 0)
                {
                    spans.Add((match.Index, end));
                }
            }

            foreach (Match construction in Regex.Matches(containmentText, @"(?:FrameworkPropertyMetadata|PropertyMetadata)\s*\("))
            {
                if (!spans.Any(span => span.Start <= construction.Index && construction.Index <= span.End))
                {
                    outsideBlocks.Add(Path.GetFileName(file) + " @" + construction.Index);
                }
            }
        }

        found.Sort(StringComparer.Ordinal);
        var expected = new[]
        {
            "Actionbar.Properties.cs:CloseButtonToolTip=CoerceCloseButtonToolTip",
            "Actionbar.Properties.cs:SelectionStringFormat=CoerceSelectionStringFormat",
            "Badge.Appearance.cs:CornerRadius=CoerceCornerRadius",
            "ComboBoxAssist.States.cs:NotFoundText=CoerceNotFoundText",
            "ComboBoxAssist.States.cs:SearchHint=CoerceSearchHint",
            "CrystalDialogBase.Properties.cs:AcceptButtonLabel=CoerceAcceptButtonLabel",
            "CrystalDialogBase.Properties.cs:CancelButtonLabel=CoerceCancelButtonLabel",
            "CrystalDialogBase.Properties.cs:RejectButtonLabel=CoerceRejectButtonLabel",
            "CrystalErrorDialog.cs:AcceptButtonLabel=CoerceAcceptButtonLabel",
            "CrystalErrorDialog.cs:Title=CoerceTitle",
            "DataGridAssist.Chrome.cs:EmptyText=CoerceEmptyText",
            "DialogHostControlBase.Commands.cs:AcceptButtonLabel=CoerceAcceptButtonLabel",
            "DialogHostControlBase.Commands.cs:CancelButtonLabel=CoerceCancelButtonLabel",
            "DialogHostControlBase.Commands.cs:RejectButtonLabel=CoerceRejectButtonLabel",
            "PackIcon.Spin.cs:SpinDuration=CoerceSpinDuration",
            "PackIconContainer.Properties.cs:SpinDuration=CoerceSpinDuration",
            "PopupBox.cs:IsEnabled=CoerceToolTipIsEnabled",
            "Snackbar.Appearance.cs:MaxToastWidth=CoerceMaxToastWidth",
            "Snackbar.Appearance.cs:MinToastWidth=CoerceMinToastWidth",
        };
        Assert.Equal(expected, found);
        Assert.True(orphanCoerce.Count == 0,
            "Register-block Coerce tokens the inventory did not capture: " + string.Join(", ", orphanCoerce));
        Assert.True(uncapturedCoerce.Count == 0,
            "Coerce-slot expressions that are not named Coerce* method groups (lambda or other non-method-group forms): " + string.Join(", ", uncapturedCoerce));
        Assert.True(outsideBlocks.Count == 0,
            "PropertyMetadata constructions outside any Register/OverrideMetadata/AddOwner block (variable-hoisted metadata escapes the inventory): " + string.Join(", ", outsideBlocks));
    }
}
