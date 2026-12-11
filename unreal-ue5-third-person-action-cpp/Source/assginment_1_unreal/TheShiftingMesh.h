// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "TheShiftingMesh.generated.h"

UCLASS()
class  ATheShiftingMesh : public AActor
{
	GENERATED_BODY()

public:
	ATheShiftingMesh();

protected:
	virtual void BeginPlay() override;

public:
	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Components")
	class UStaticMeshComponent* MeshComponent;

	UPROPERTY(EditAnywhere, Category = "Meshes")
	UStaticMesh* MeshA;

	UPROPERTY(EditAnywhere, Category = "Meshes")
	UStaticMesh* MeshB;

	bool bUsingMeshA = true;

	void ChangeMesh();
};
