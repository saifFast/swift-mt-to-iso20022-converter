# SwiftMT.UI

Angular UI for the MT → ISO 20022 converter: paste an MT103 on the left, click Convert, read the pacs.008 on the right.

Currently runs on dummy data (`src/app/converter.service.ts`); swap in the real API call there.

```bash
npm install
npm start      # http://localhost:4200
npm test
npm run build
```
