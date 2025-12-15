package hr.algebra.application;

import hr.algebra.adapter.FileHandlerAdapter;

public class FileController {

    private final FileHandlerAdapter adapter;

    public FileController(FileHandlerAdapter adapter) {
        this.adapter = adapter;
    }

    public void onPost(String filePath) {
        // I will not call this and make data conversion in this method !!
        //
        // minioMockService.Upload(byte[], filePath)
        //
        // Instead I will use this:
        adapter.uploadFile(filePath);
    }

}
