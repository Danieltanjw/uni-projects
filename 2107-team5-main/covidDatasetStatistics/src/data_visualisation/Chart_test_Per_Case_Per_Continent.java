/*
 * Done by: Brandon Neo
 */
package data_visualisation;

import java.awt.Font;
import java.io.File;
import java.io.File;  // Import the File class
import java.io.FileNotFoundException;  // Import this class to handle errors
import java.util.Scanner; // Import the Scanner class to read text files
import java.io.IOException;

import org.jfree.chart.ChartFactory;
import org.jfree.chart.ChartUtilities;
import org.jfree.chart.JFreeChart;
import org.jfree.chart.axis.NumberAxis;
import org.jfree.chart.labels.ItemLabelAnchor;
import org.jfree.chart.labels.ItemLabelPosition;
import org.jfree.chart.labels.StandardCategoryItemLabelGenerator;
import org.jfree.chart.plot.CategoryPlot;
import org.jfree.chart.plot.PlotOrientation;
import org.jfree.chart.renderer.category.CategoryItemRenderer;
import org.jfree.ui.TextAnchor;

public class Chart_test_Per_Case_Per_Continent {
		private static org.jfree.data.category.DefaultCategoryDataset createBarDataset(
				int testPerCase[], String continentLegend[], String continentXAxis[]) {
			org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
		      for (int i = 0; i < 6; i++) {
		    	  dataset.addValue(testPerCase[i], continentLegend[i] , continentXAxis[i]); // display test per case in the bar chart
		      }
		      return dataset;
		   }
		
		public static void main(String[] args) {
			// TODO Auto-generated method stub
			
			 // Title of chart
			 
			String TAG = "Average Test Per Case Per Continent in the Past 2 Weeks";
			String chartTitle = TAG;
			
			
			String continents[] = {"","","","","",""};
			
			 // y Axis Label
			 
			String yAxisLabel = "Continent";
			
			 // x Axis Label
			 
			String xAxisLabel = "Average Test Per Case in the Past 2 Weeks";
			
			 // condition for FOR LOOP
			 
			int lineCounter = 0;
			
			 // index of ALL CONTINENTS
			 
			int continentIndex[] = new int[6];
			
			// initialise the key array
			String keyFromOutput[] = new String[54];
			int testPerCase[] = {0,0,0,0,0,0};
			
			try {
				
				 // hard code path of txt file from OUTPUTPATH in driver.java
				 // ingredient for parsing the barchart
				 
		      File myObj = new File("/home/phamvanvung/testPerCasePerContinent/part-r-00000");
		      Scanner myReader = new Scanner(myObj);
		      while (myReader.hasNextLine()) {
		    	  
		    	   // Read line by line
		    	   
		        String data = myReader.nextLine();
		        
		         // end of text file then break from while loop
		         
		        if (data != null) {   
		        	
		        	 // Txt file is TAB DELIMITED
		        	 
			        String[] delimitedArray = data.split("\t", 2);
			        int total=0;
			         // First column of xt file
			      // System.out.println(delimitedArray);
			        keyFromOutput[lineCounter] = delimitedArray[0];
			      //  System.out.println(  keyFromOutput[lineCounter]);
			        String tempStringArray[] = keyFromOutput[lineCounter].split(" ");
			     //   System.out.println(  tempStringArray[1]);
			        if (tempStringArray[0].length() > 0 && tempStringArray[1].length() > 0) {
			        	   //System.out.println(  tempStringArray[1]);
			        	if (tempStringArray[0].equals("Asia")) {
			        		//System.out.println(tempStringArray[1]);
			        		continents[0] = tempStringArray[0];
			        		testPerCase[0] += Integer.parseInt(tempStringArray[1]);
			        		// System.out.println(testPerCase[0]);
			        	}
			        	
			        	else if (tempStringArray[0].equals("Europe")) {
			        		continents[1] = tempStringArray[0];
					        testPerCase[1] += (int) Double.parseDouble(tempStringArray[1]);
			        	}
			        	else if (tempStringArray[0].equals("NorthAmerica")) {
			        		continents[2] = tempStringArray[0];
					        testPerCase[2] += Integer.parseInt(tempStringArray[1]);
			        	}
			        	else if (tempStringArray[0].equals("Oceania")) {
			        		continents[3] = tempStringArray[0];
					        testPerCase[3] += Integer.parseInt(tempStringArray[1]);
			        	}
			        	else if (tempStringArray[0].equals("SouthAmerica")) {
			        		continents[4] = tempStringArray[0];
					        testPerCase[4] += Integer.parseInt(tempStringArray[1]);
			        	}
			        	else if (tempStringArray[0].equals("Zealandia")) {
			        		continents[5] = tempStringArray[0];
					        testPerCase[5] += Integer.parseInt(tempStringArray[1]);
			        	}
			        	
			        }
			        
			        
			         // Increment the condition for FOR LOOP
			         
			        lineCounter++;
		        }
		      }
		      myReader.close();
		    } catch (FileNotFoundException e) {
		      System.out.println("An error occurred.");
		      e.printStackTrace();
		    }		
			
			 // Populate bar chart with title, y axis and x axis, 
			 // dataset (consisting of ratio, density, total case, barchartarray meaning 3 types of bar chart per country, 
			 // country names, and 5 meaning top 5)
			 
			//double[], double[], int[], string[], string[]
			JFreeChart testPerCase_barChart = ChartFactory.createStackedBarChart(
			         chartTitle,
			         yAxisLabel, xAxisLabel,
			         createBarDataset(testPerCase, continents, continents),
			         PlotOrientation.VERTICAL,
			         true,true,false);
			
			CategoryPlot plot = testPerCase_barChart.getCategoryPlot();
			Font font3 = new Font("Roboto", Font.PLAIN, 25); 
			plot.getDomainAxis().setLabelFont(font3);
			plot.getDomainAxis().setTickLabelFont(font3);
			plot.getRangeAxis().setLabelFont(font3);
			plot.getRangeAxis().setTickLabelFont(font3);

	/*
	 * To put the values on top the bar chart
	 * COPY and PASTE WILL DO
	*/

			CategoryItemRenderer renderer = ((CategoryPlot)testPerCase_barChart.getPlot()).getRenderer();

	        renderer.setBaseItemLabelGenerator(new StandardCategoryItemLabelGenerator());
	        renderer.setBaseItemLabelsVisible(true);
	        ItemLabelPosition position = new ItemLabelPosition(ItemLabelAnchor.OUTSIDE12, 
	                TextAnchor.TOP_CENTER);
	        renderer.setBasePositiveItemLabelPosition(position);    
	        renderer.setBaseItemLabelFont(font3);
	        
	         // If you want to narrow the yaxis to make the y values readable
	         
	        
//			CategoryPlot plot = (CategoryPlot) totalCase_popDensity_ratio_lineChart.getPlot();
//			NumberAxis rangeAxis = (NumberAxis) plot.getRangeAxis();
//			rangeAxis.setRange(topBracket5Ratio[4]-100, topBracket5Ratio[0]);
			
	        
	         // If you are a 1920x1080 reso, this will be around 70% of your screen
	         
	        
			int width = 1920;     //Width of the image           
			int height = 1080;    //Height of the image    
			
			
			 // Meaningful name for your chart in PNG
			 // found in /home/git/2107-team5/covidDatasetStatistics
			 
			
			File top5_barChart_FileObj = new File( "average_test_per_case_bar_chart.png" );  
			try {
				ChartUtilities.saveChartAsPNG( top5_barChart_FileObj, testPerCase_barChart, width, height);
			} catch (IOException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}
			
		}
		
		

	}