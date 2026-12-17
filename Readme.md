<!-- default badges list -->
![](https://img.shields.io/endpoint?url=https://codecentral.devexpress.com/api/v1/VersionRange/250005144/26.1.5%2B)
[![](https://img.shields.io/badge/Open_in_DevExpress_Support_Center-FF7200?style=flat-square&logo=DevExpress&logoColor=white)](https://supportcenter.devexpress.com/ticket/details/T873926)
[![](https://img.shields.io/badge/📖_How_to_use_DevExpress_Examples-e9f6fc?style=flat-square)](https://docs.devexpress.com/GeneralInformation/403183)
[![](https://img.shields.io/badge/💬_Leave_Feedback-feecdd?style=flat-square)](#does-this-example-address-your-development-requirementsobjectives)
<!-- default badges end -->

# Grid for Blazor - How to use DxUpload component to upload images to the grid

This example demonstrates how to use the [DxUpload](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxUpload) component inside the grid edit form template to upload images to the server and then display them in the grid.

> [!WARNING]
> This example is not secure enough to use as is in production. Its upload endpoint is simplified to focus on the `DxUpload` and grid integration: it has no authentication or authorization, no antiforgery protection, and limited server-side validation.
>
> The component's client-side settings (`AllowedFileExtensions`, `MaxFileSize`) only improve the user experience and can be bypassed. In your project, validate every upload on the server.


![Edit form with DxUpload component](grid-edit-form.png)

In this example, the data source contains paths to images that are maintained on the server. [DxGrid](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid) displays the images in the cell template ([CellDisplayTemplate](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGridDataColumn.CellDisplayTemplate)).

```razor
<DxGridDataColumn FieldName=@nameof(TestModel.ImageUrl) Caption="Image">
    <CellDisplayTemplate>
        <img style="max-width:300px" src="@context.Value" />
    </CellDisplayTemplate>
</DxGridDataColumn>
```

The grid edit form template ([EditFormTemplate](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxGrid.EditFormTemplate)) contains [DxUpload](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxUpload) component that allows you to upload images to the server. 


```razor
<EditFormTemplate Context="EditFormContext">
    @{
        var item = (TestModel)EditFormContext.EditModel;
    }
    <DxFormLayout CssClass="w-100">
        <DxFormLayoutItem Caption="Name:">
            @EditFormContext.GetEditor("Name")
        </DxFormLayoutItem>
        <DxFormLayoutItem>
            <img style="max-width:300px" src="@item.ImageUrl" />
        </DxFormLayoutItem>
        <DxFormLayoutItem>
            <DxUpload Name="ImageUpload" FileUploaded="@((args) => OnFileUploaded(args, item))"
                UploadUrl="@GetUploadUrl("/api/Upload/UploadFile/")" ChunkSize="20000" ShowFileList="false"
                MaxFileSize="@Controllers.UploadController.MaxFileSize"
                AllowedFileExtensions="@AllowedFileExtensions">
            </DxUpload>
        </DxFormLayoutItem>
    </DxFormLayout>
</EditFormTemplate>
```

The `MaxFileSize` and `AllowedFileExtensions` values come from `UploadController`, which applies the same limits on the server.

```csharp
readonly List<string> AllowedFileExtensions = Controllers.UploadController.AllowedFileExtensions.ToList();
```

After an image is uploaded, the [FileUploaded](https://docs.devexpress.com/Blazor/DevExpress.Blazor.DxUpload.FileUploaded) event handler saves the image's path to the corresponding row's edit model.

```csharp
protected void OnFileUploaded(FileUploadEventArgs args, TestModel item) {
    var fileUrl = _fileUrlStorageService.Get(Guid.Parse(args.FileInfo.Guid));
    item.ImageUrl = fileUrl;
}
```

<!-- default file list -->
## Files to Review

* [Index.razor](./CS/UsingUploadEditDataGrid/Pages/Index.razor)
* [UploadController.cs](./CS/UsingUploadEditDataGrid/Controllers/UploadController.cs)
* [FileUrlStorageService.cs](./CS/UsingUploadEditDataGrid/Data/FileUrlStorageService.cs)
* [TestModelService.cs](./CS/UsingUploadEditDataGrid/Data/TestModelService.cs)
<!-- default file list end -->

## Documentation

* [Edit Data and Validate Input](http://docs.devexpress.com/Blazor/403454/grid/edit-data-and-validate-input)
<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=blazor-grid-upload-image-with-upload-control&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=blazor-grid-upload-image-with-upload-control&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
