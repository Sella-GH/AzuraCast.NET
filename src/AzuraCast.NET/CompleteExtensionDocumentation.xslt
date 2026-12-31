<?xml version="1.0" encoding="utf-8"?>
<!-- The compiler documents a method of an extension block with an inheritdoc to a name of its own, and the receiver on a third entry. This writes both texts to the method itself (docs/500-operations/005-ci.md#the-reference-of-the-extension-methods). -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output encoding="utf-8" />
  <xsl:key name="member" match="member" use="@name" />

  <xsl:template match="@*|node()">
    <xsl:copy><xsl:apply-templates select="@*|node()" /></xsl:copy>
  </xsl:template>

  <xsl:template match="member[not(contains(@name, '&lt;G&gt;$'))]/inheritdoc[contains(@cref, '&lt;G&gt;$')]">
    <xsl:variable name="group" select="concat('T:', substring-before(substring-after(@cref, ':'), '&lt;G&gt;$'), '&lt;G&gt;$', substring-before(substring-after(@cref, '&lt;G&gt;$'), '.'), '.&lt;M&gt;$')" />
    <xsl:variable name="blocks" select="/doc/members/member[starts-with(@name, $group)]" />
    <xsl:if test="count($blocks) != 1">
      <xsl:message terminate="yes">The receiver of <xsl:value-of select="../@name" /> has <xsl:value-of select="count($blocks)" /> documented extension blocks instead of one.</xsl:message>
    </xsl:if>
    <xsl:copy-of select="$blocks/node()" />
    <xsl:copy-of select="key('member', @cref)/node()" />
  </xsl:template>
</xsl:stylesheet>
