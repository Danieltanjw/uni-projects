/*
 * Done by: Daniel Tan
 */
package data_visualisation;

import java.awt.Font;
import java.io.File;
import java.io.File;  // Import the File class
import java.io.FileNotFoundException;  // Import this class to handle errors
import java.util.ArrayList;
import java.util.Collections;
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

public class Chart_EOCM{
	private static org.jfree.data.category.DefaultCategoryDataset top5Stringency(ArrayList<EOCM_Graph_Object> arList) {
		org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
	      for (EOCM_Graph_Object obj : arList) {
	    	  dataset.addValue(obj.getPercentage(), Double.toString(obj.getPercentage()) , (obj.getCountry()+"("+obj.getStringency()+")"));
	    	  }
	      return dataset;
	   }
	private static org.jfree.data.category.DefaultCategoryDataset bot5Stringency(ArrayList<EOCM_Graph_Object> arList) {
		org.jfree.data.category.DefaultCategoryDataset dataset = new org.jfree.data.category.DefaultCategoryDataset( );
	      for (EOCM_Graph_Object obj : arList) {
	    	  dataset.addValue(obj.getPercentage(), Double.toString(obj.getPercentage()) , (obj.getCountry()+"("+obj.getStringency()+")"));
	    	  }
	      return dataset;
	   }
	public static void main(String[] args) {
		String TAG1 = "Percentage of Covid-19 cases in the population(Top 5 Stringency)";
		String TAG2 = "Percentage of Covid-19 cases in the population(Lowest 5 Stringency)";
		String chartTitle = TAG1;
		String chartTitle2 = TAG2;
		/*
		 * y Axis Label
		 */
		String yAxisLabel = "% Of Covid in the population";
		/*
		 * x Axis Label
		 */
		String xAxisLabel = "Country";

		ArrayList<EOCM_Graph_Object> eocmList = new ArrayList<EOCM_Graph_Object>();
	        ArrayList<EOCM_Graph_Object> top5Stringency = new ArrayList<EOCM_Graph_Object>();
	        ArrayList<EOCM_Graph_Object> bot5Stringency = new ArrayList<EOCM_Graph_Object>();


	        try {
	            // hard code path of txt file from OUTPUTPATH in driver.java	
	            // ingredient for parsing the barchart
	            File myObj = new File("/home/phamvanvung/OutputHolder/part-r-00000"); //change path
		      Scanner myReader = new Scanner(myObj);
		      while (myReader.hasNextLine()) {
	                String data = myReader.nextLine();
	                if (data != null) {   
	                       String[] countrynames = data.split("\t");
	                       String[] addData = countrynames[1].split("_");
	                       EOCM_Graph_Object ego = new EOCM_Graph_Object(countrynames[0].toString(), Double.parseDouble(addData[0].toString()), Double.parseDouble(addData[1]), Integer.parseInt(addData[3]), Integer.parseInt(addData[2]));
	                       eocmList.add(ego);
	                 }
	            }
		   myReader.close();
	           Collections.sort(eocmList, EOCM_Graph_Object.stringencyOrderDes);
	 	   for(int i = 0; i<5; i++){
	 	      top5Stringency.add(eocmList.get(i));
	 	      System.out.println(eocmList.get(i).getStringency() + eocmList.get(i).getCountry() + " Population " + eocmList.get(i).getPopulation() +" Cases " + eocmList.get(i).getTotalcases());
	 	   }
	 	  Collections.sort(eocmList, EOCM_Graph_Object.stringencyOrderAsc);
	 	   for(int i = 0; i<5; i++){
	 	      bot5Stringency.add(eocmList.get(i));
	 	      System.out.println(eocmList.get(i).getStringency() + eocmList.get(i).getCountry() + " Population " + eocmList.get(i).getPopulation() +" Cases " + eocmList.get(i).getTotalcases());
	 	      
	 	   }
	        }catch (FileNotFoundException e) {
	             System.out.println("An error occurred.");
	             e.printStackTrace();
	         }
		
		
		

		JFreeChart eocm_Top5_Stringency_Chart = ChartFactory.createStackedBarChart(
		         chartTitle,
		         xAxisLabel, yAxisLabel,
		         top5Stringency(top5Stringency),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		CategoryPlot plot = eocm_Top5_Stringency_Chart.getCategoryPlot();
		Font font3 = new Font("Roboto", Font.PLAIN, 13); 
		plot.getDomainAxis().setLabelFont(font3);
		plot.getDomainAxis().setTickLabelFont(font3);
		plot.getRangeAxis().setLabelFont(font3);
		plot.getRangeAxis().setTickLabelFont(font3);

		
		CategoryItemRenderer renderer = ((CategoryPlot)eocm_Top5_Stringency_Chart.getPlot()).getRenderer();

                renderer.setBaseItemLabelGenerator(new StandardCategoryItemLabelGenerator());
                renderer.setBaseItemLabelsVisible(true);
                ItemLabelPosition position = new ItemLabelPosition(ItemLabelAnchor.CENTER, 
                    TextAnchor.TOP_CENTER);
           
                renderer.setBasePositiveItemLabelPosition(position);
        

        
		int width = 900;    /* Width of the image */          
		int height = 400;   /* Height of the image */   

		File lineChartFileObj = new File( "eocm_Top5_Stringency_Chart.png" );                        
		try {
			ChartUtilities.saveChartAsPNG( lineChartFileObj, eocm_Top5_Stringency_Chart, width, height);
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
		
		JFreeChart eocm_Bot5_Stringency_Chart = ChartFactory.createStackedBarChart(
		         chartTitle2,
		         xAxisLabel, yAxisLabel,
		         bot5Stringency(bot5Stringency),
		         PlotOrientation.VERTICAL,
		         true,true,false);
		CategoryPlot plot2 = eocm_Bot5_Stringency_Chart.getCategoryPlot();
		plot.getDomainAxis().setLabelFont(font3);
		plot.getDomainAxis().setTickLabelFont(font3);
		plot.getRangeAxis().setLabelFont(font3);
		plot.getRangeAxis().setTickLabelFont(font3);

		
		CategoryItemRenderer renderer2 = ((CategoryPlot)eocm_Bot5_Stringency_Chart.getPlot()).getRenderer();

               renderer2.setBaseItemLabelGenerator(new StandardCategoryItemLabelGenerator());
               renderer2.setBaseItemLabelsVisible(true);
          
               renderer.setBasePositiveItemLabelPosition(position);
       


		File lineChartFileObj2 = new File( "eocm_Bot5_Stringency_Chart.png" );                        
		try {
			ChartUtilities.saveChartAsPNG( lineChartFileObj2, eocm_Bot5_Stringency_Chart, width, height);
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
	}

}