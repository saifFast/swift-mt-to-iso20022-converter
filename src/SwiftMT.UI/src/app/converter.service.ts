import { Injectable } from '@angular/core';

export interface ConversionResult {
  success: boolean;
  xml?: string;
  warnings: string[];
  errors: string[];
}

export const DUMMY_MT103 = `{1:F01BANKUS33AXXX0000000000}{2:I103BANKDEFFXXXXN}{4:
:20:REF123456789
:23B:CRED
:32A:240115USD1234,56
:50K:/12345678
JOHN DOE
123 MAIN STREET
NEW YORK US
:59:/DE89370400440532013000
ACME GMBH
HAUPTSTRASSE 1
10115 BERLIN DE
:70:INVOICE 2024-001
:71A:SHA
-}`;

export const DUMMY_PACS008 = `<?xml version="1.0" encoding="UTF-8"?>
<Document xmlns="urn:iso:std:iso:20022:tech:xsd:pacs.008.001.14">
  <FIToFICstmrCdtTrf>
    <GrpHdr>
      <MsgId>REF123456789</MsgId>
      <CreDtTm>2024-01-15T10:00:00Z</CreDtTm>
      <NbOfTxs>1</NbOfTxs>
      <SttlmInf><SttlmMtd>INDA</SttlmMtd></SttlmInf>
    </GrpHdr>
    <CdtTrfTxInf>
      <PmtId>
        <InstrId>REF123456789</InstrId>
        <EndToEndId>NOTPROVIDED</EndToEndId>
      </PmtId>
      <IntrBkSttlmAmt Ccy="USD">1234.56</IntrBkSttlmAmt>
      <IntrBkSttlmDt>2024-01-15</IntrBkSttlmDt>
      <ChrgBr>SHAR</ChrgBr>
      <Dbtr><Nm>JOHN DOE</Nm></Dbtr>
      <Cdtr><Nm>ACME GMBH</Nm></Cdtr>
    </CdtTrfTxInf>
  </FIToFICstmrCdtTrf>
</Document>`;

/** Dummy implementation. Replace the body with an HTTP call to POST /api/convert once the backend exists. */
@Injectable({ providedIn: 'root' })
export class ConverterService {
  async convert(mt: string): Promise<ConversionResult> {
    if (!mt.trim()) {
      return { success: false, warnings: [], errors: ['Paste an MT103 message first.'] };
    }
    return { success: true, xml: DUMMY_PACS008, warnings: ['Dummy output: backend not connected yet.'], errors: [] };
  }
}
