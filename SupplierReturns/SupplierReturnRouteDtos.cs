/*
DTO request types generated from the live Jiwa API metadata for Supplier Returns routes
missing from dtos.cs. The API does not expose a generated request type for the
ExchangedItems collection GET, so that one is represented from the live RestPaths entry.
*/
using System;
using System.Collections.Generic;
using ServiceStack;
using JiwaFinancials.Jiwa.JiwaServiceModel.SupplierReturns.Credits;
using JiwaFinancials.Jiwa.JiwaServiceModel.Documents;
using JiwaFinancials.Jiwa.JiwaServiceModel.Notes;
using JiwaFinancials.Jiwa.JiwaServiceModel;
using JiwaFinancials.Jiwa.JiwaServiceModel.CustomFields;

namespace JiwaFinancials.Jiwa.JiwaServiceModel
{
    [Route("/SupplierReturns/Credit/{CreditID}/Documents/{DocumentID}", "DELETE")]
    public partial class SupplierReturnCreditDocumentDELETERequest : IReturnVoid
    {
        public virtual string CreditID { get; set; }
        public virtual string DocumentID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Documents/{DocumentID}", "GET")]
    public partial class SupplierReturnCreditDocumentGETRequest : IReturn<Document>
    {
        public virtual string CreditID { get; set; }
        public virtual string DocumentID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Documents/{DocumentID}", "PATCH")]
    public partial class SupplierReturnCreditDocumentPATCHRequest : Document, IReturn<Document>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Documents", "POST")]
    public partial class SupplierReturnCreditDocumentPOSTRequest : Document, IReturn<Document>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Documents", "GET")]
    public partial class SupplierReturnCreditDocumentsGETManyRequest : IReturn<List<Document>>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/DocumentTypes/{DocumentTypeID}", "DELETE")]
    public partial class SupplierReturnCreditDocumentTypeDELETERequest : IReturnVoid
    {
        public virtual string DocumentTypeID { get; set; }
    }

    [Route("/SupplierReturns/Credit/DocumentTypes/{DocumentTypeID}", "GET")]
    public partial class SupplierReturnCreditDocumentTypeGETRequest : IReturn<DocumentType>
    {
        public virtual string DocumentTypeID { get; set; }
    }

    [Route("/SupplierReturns/Credit/DocumentTypes/{DocumentTypeID}", "PATCH")]
    public partial class SupplierReturnCreditDocumentTypePATCHRequest : DocumentType, IReturn<DocumentType>
    {
    }

    [Route("/SupplierReturns/Credit/DocumentTypes", "POST")]
    public partial class SupplierReturnCreditDocumentTypePOSTRequest : DocumentType, IReturn<DocumentType>
    {
    }

    [Route("/SupplierReturns/Credit/DocumentTypes", "GET")]
    public partial class SupplierReturnCreditDocumentTypesGETManyRequest : IReturn<List<DocumentType>>
    {
    }

    public partial class SupplierReturnCreditExchangedItem : ExchangeLine
    {
    }

    [Route("/SupplierReturns/Credit/{CreditID}/ExchangedItems/{SupplierReturnCreditExchangedItemID}", "DELETE")]
    public partial class SupplierReturnCreditExchangedItemDELETERequest : IReturnVoid
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditExchangedItemID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/ExchangedItems/{SupplierReturnCreditExchangedItemID}", "GET")]
    public partial class SupplierReturnCreditExchangedItemGETRequest : IReturn<SupplierReturnCreditExchangedItem>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditExchangedItemID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/ExchangedItems/{SupplierReturnCreditExchangedItemID}", "PATCH")]
    public partial class SupplierReturnCreditExchangedItemPATCHRequest : SupplierReturnCreditExchangedItem, IReturn<SupplierReturnCreditExchangedItem>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditExchangedItemID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/ExchangedItems", "POST")]
    public partial class SupplierReturnCreditExchangedItemPOSTRequest : SupplierReturnCreditExchangedItem, IReturn<SupplierReturnCreditExchangedItem>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/ExchangedItems", "GET")]
    public partial class SupplierReturnCreditExchangedItemsGETManyRequest : IReturn<List<SupplierReturnCreditExchangedItem>>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines/{SupplierReturnCreditLineID}", "DELETE")]
    public partial class SupplierReturnCreditLineDELETERequest : IReturnVoid
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines/{SupplierReturnCreditLineID}", "GET")]
    public partial class SupplierReturnCreditLineGETRequest : IReturn<Line>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines/{SupplierReturnCreditLineID}", "PATCH")]
    public partial class SupplierReturnCreditLinePATCHRequest : Line, IReturn<Line>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines", "POST")]
    public partial class SupplierReturnCreditLinePOSTRequest : Line, IReturn<Line>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines", "GET")]
    public partial class SupplierReturnCreditLinesGETManyRequest : IReturn<List<Line>>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Notes/{NoteID}", "DELETE")]
    public partial class SupplierReturnCreditNoteDELETERequest : IReturnVoid
    {
        public virtual string CreditID { get; set; }
        public virtual string NoteID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Notes/{NoteID}", "GET")]
    public partial class SupplierReturnCreditNoteGETRequest : IReturn<Note>
    {
        public virtual string CreditID { get; set; }
        public virtual string NoteID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Notes/{NoteID}", "PATCH")]
    public partial class SupplierReturnCreditNotePATCHRequest : Note, IReturn<Note>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Notes", "POST")]
    public partial class SupplierReturnCreditNotePOSTRequest : Note, IReturn<Note>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Notes", "GET")]
    public partial class SupplierReturnCreditNotesGETManyRequest : IReturn<List<Note>>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/NoteTypes/{NoteTypeID}", "DELETE")]
    public partial class SupplierReturnCreditNoteTypeDELETERequest : IReturnVoid
    {
        public virtual string NoteTypeID { get; set; }
    }

    [Route("/SupplierReturns/Credit/NoteTypes/{NoteTypeID}", "GET")]
    public partial class SupplierReturnCreditNoteTypeGETRequest : IReturn<NoteType>
    {
        public virtual string NoteTypeID { get; set; }
    }

    [Route("/SupplierReturns/Credit/NoteTypes/{NoteTypeID}", "PATCH")]
    public partial class SupplierReturnCreditNoteTypePATCHRequest : NoteType, IReturn<NoteType>
    {
    }

    [Route("/SupplierReturns/Credit/NoteTypes", "POST")]
    public partial class SupplierReturnCreditNoteTypePOSTRequest : NoteType, IReturn<NoteType>
    {
    }

    [Route("/SupplierReturns/Credit/NoteTypes", "GET")]
    public partial class SupplierReturnCreditNoteTypesGETManyRequest : IReturn<List<NoteType>>
    {
    }

    [Route("/SupplierReturns/Credit/{CreditID}", "PATCH")]
    public partial class SupplierReturnCreditPATCHRequest : Credit, IReturn<Credit>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit", "POST")]
    public partial class SupplierReturnCreditPOSTRequest : Credit, IReturn<Credit>
    {
    }

    [Route("/SupplierReturns/Credit/{CreditID}/CustomFieldValues", "GET")]
    public partial class SupplierReturnCreditCustomFieldValuesGETManyRequest : IReturn<List<CustomFieldValue>>
    {
        public virtual string CreditID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/CustomFieldValues/{SettingID}", "GET")]
    public partial class SupplierReturnCreditCustomFieldValueGETRequest : IReturn<CustomFieldValue>
    {
        public virtual string CreditID { get; set; }
        public virtual string SettingID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/CustomFieldValues/{SettingID}", "PATCH")]
    public partial class SupplierReturnCreditCustomFieldValuePATCHRequest : CustomFieldValue, IReturn<CustomFieldValue>
    {
        public virtual string CreditID { get; set; }
        public virtual string SettingID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines/{SupplierReturnCreditLineID}/CustomFieldValues", "GET")]
    public partial class SupplierReturnCreditLineCustomFieldValuesGETManyRequest : IReturn<List<CustomFieldValue>>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines/{SupplierReturnCreditLineID}/CustomFieldValues/{SettingID}", "GET")]
    public partial class SupplierReturnCreditLineCustomFieldValueGETRequest : IReturn<CustomFieldValue>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
        public virtual string SettingID { get; set; }
    }

    [Route("/SupplierReturns/Credit/{CreditID}/Lines/{SupplierReturnCreditLineID}/CustomFieldValues/{SettingID}", "PATCH")]
    public partial class SupplierReturnCreditLineCustomFieldValuePATCHRequest : CustomFieldValue, IReturn<CustomFieldValue>
    {
        public virtual string CreditID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
        public virtual string SettingID { get; set; }
    }

    [Route("/SupplierReturns/Credit/CustomFields", "GET")]
    public partial class SupplierReturnCreditCustomFieldsGETManyRequest : IReturn<List<CustomField>>
    {
    }

    [Route("/SupplierReturns/Credit/Lines/CustomFields", "GET")]
    public partial class SupplierReturnCreditLineCustomFieldsGETManyRequest : IReturn<List<CustomField>>
    {
    }
}

namespace JiwaFinancials.Jiwa.JiwaServiceModel.SupplierReturns.Credits
{
    public partial class ExchangeLine
    {
        public virtual string RecID { get; set; }
        public virtual string InventoryID { get; set; }
        public virtual string SupplierReturnCreditLineID { get; set; }
        public virtual decimal? Quantity { get; set; }
        public virtual string Remark { get; set; }
        public virtual decimal? UnitCreditValue { get; set; }
        public virtual decimal? TotalCreditValue { get; set; }
        public virtual decimal? FXUnitCreditValue { get; set; }
        public virtual decimal? FXTotalCreditValue { get; set; }
        public virtual decimal? FXRate { get; set; }
    }
}
