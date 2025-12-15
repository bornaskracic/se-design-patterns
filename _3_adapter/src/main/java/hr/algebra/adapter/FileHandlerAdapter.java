package hr.algebra.adapter;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Paths;


import hr.algebra.application.MockMinioLibrary;

public class FileHandlerAdapter implements FileHandler {

    private final MockMinioLibrary adaptedMinio;

    public FileHandlerAdapter(MockMinioLibrary adapted) {
        this.adaptedMinio = adapted;
    }

    @Override
    public void uploadFile(String filePath) {
        // usually data conversion will be required to call the adapted method from adapted minio service
        byte[] fileContent = new byte[0];
        try {
            fileContent = Files.readAllBytes(Paths.get(filePath));
        } catch (IOException e) {
            System.err.println(e.getMessage());
        }

        String[] fileParts = filePath.split("/");
        String fileName = fileParts[fileParts.length - 1];
        adaptedMinio.upload(fileContent, fileName);
    }
}
