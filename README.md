# YukkuriMovieMaker.Generator
YMM4用のソースジェネレーターです

## AutoGenLocalizerPluginGenerator
### 概要
csv形式の翻訳ファイルからresx及びclassファイルを生成します

- `YukkuriMovieMaker.Generator`（ソースジェネレーター）: `[AutoGenLocalizer]`付きpartial classにキーごとのプロパティを生成する
- `YukkuriMovieMaker.Generator.Build`（MSBuildタスク）: csvから言語別resxを生成する。`YukkuriMovieMaker.Generator.targets`から`PrepareResources`の前に実行され、
  同じビルドでresxが埋め込まれる（ソースジェネレーター内で書くとresxの埋め込みに間に合わず、2回目のビルドまで反映されない）

### 使い方
1. ソースジェネレーターを使用したいプロジェクトが存在するリポジトリのサブモジュールとしてYukkuriMovieMaker.Generatorを追加する
```
git submodule add https://github.com/manju-summoner/YukkuriMovieMaker.Generator.git
```
2. ソリューションを右クリック → 追加 → 既存のプロジェクト からYukkuriMovieMaker.GeneratorとYukkuriMovieMaker.Generator.Buildを追加する
3. YukkuriMovieMaker.GeneratorとYukkuriMovieMaker.Generator.Buildをビルドする
4. ソースジェネレーターを使用したいプロジェクトのcsprojを開き、以下のように編集する
```xml
  <ItemGroup>
    <ProjectReference Include="..\YukkuriMovieMaker.Generator\YukkuriMovieMaker.Generator\YukkuriMovieMaker.Generator.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />   
    <AdditionalFiles Include="**/*.csv" />
  </ItemGroup>
  <Import Project="..\YukkuriMovieMaker.Generator\YukkuriMovieMaker.Generator.targets" />
```
5. VisualStudioを再起動する
6. csvファイルを追加する。（例: Translate.csv）
```csv
Key,comment,ja-jp,en-us,zh-cn,zh-tw,ko-kr,es-es,ar-sa,id-id,
SampleKey,コメント,サンプル,Sample,示例,範例,샘플,Muestra,عينة,Mencicipi,
```
7. csvファイルと同じフォルダに、csvファイルと同名のpartial classを作成し、[AutoGenLocalizer]属性を付与する。（例: Translate.cs）
```cs
using YukkuriMovieMaker.Generator;

[AutoGenLocalizer]
partial class Translate
{

}
```
